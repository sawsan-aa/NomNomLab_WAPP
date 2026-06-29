using System;
using System.Data;

namespace NomNomLab_WAPP
{
    // All the "game" rules live here (points, streaks, badges, unlocking labs)
    // so the pages don't have to repeat them. Keeping them in one place means
    // a kid gets the same rewards no matter which page finishes a session.
    public static class Gamification
    {
        public const int SessionPoints = 50;
        public const int QuizPassPoints = 30;
        public const int PerfectBonus = 20;

        // ---------------- points & streak ----------------

        public static void AddPoints(int kidId, int amount)
        {
            Db.Run("UPDATE Users SET Points = Points + @p WHERE UserId=@id",
                Db.P("@p", amount), Db.P("@id", kidId));
        }

        public static void UpdateStreak(int kidId)
        {
            DataTable dt = Db.GetTable("SELECT StreakDays, LastActiveDate FROM Users WHERE UserId=@id",
                Db.P("@id", kidId));
            if (dt.Rows.Count == 0) return;

            int streak = Convert.ToInt32(dt.Rows[0]["StreakDays"]);
            DateTime today = DateTime.Today;

            if (dt.Rows[0]["LastActiveDate"] == DBNull.Value)
            {
                streak = 1;
            }
            else
            {
                DateTime last = Convert.ToDateTime(dt.Rows[0]["LastActiveDate"]).Date;
                if (last == today)
                {
                    // already active today - leave the streak as it is
                }
                else if (last == today.AddDays(-1))
                {
                    streak = streak + 1;   // came back the very next day, nice!
                }
                else
                {
                    streak = 1;            // missed a day, start again
                }
            }

            Db.Run("UPDATE Users SET StreakDays=@s, LastActiveDate=@d WHERE UserId=@id",
                Db.P("@s", streak), Db.P("@d", today), Db.P("@id", kidId));
        }

        // ---------------- progress checks ----------------

        public static bool IsSessionDone(int kidId, int sessionId)
        {
            object o = Db.GetValue(
                "SELECT COUNT(*) FROM Progress WHERE KidId=@k AND SessionId=@s AND Status='completed'",
                Db.P("@k", kidId), Db.P("@s", sessionId));
            return Convert.ToInt32(o) > 0;
        }

        public static bool LabAssessmentPassed(int kidId, int labId)
        {
            object o = Db.GetValue(
                "SELECT COUNT(*) FROM Progress p JOIN Quizzes q ON p.QuizId = q.QuizId " +
                "WHERE p.KidId=@k AND q.LabId=@l AND q.IsLabAssessment=1 AND p.Status='passed'",
                Db.P("@k", kidId), Db.P("@l", labId));
            return Convert.ToInt32(o) > 0;
        }

        public static bool IsLabUnlocked(int kidId, int labId)
        {
            // if an admin locked it, it stays locked for everyone
            object locked = Db.GetValue("SELECT LockedByAdmin FROM Labs WHERE LabId=@l", Db.P("@l", labId));
            if (locked != null && Convert.ToBoolean(locked)) return false;

            object ord = Db.GetValue("SELECT OrderNo FROM Labs WHERE LabId=@l", Db.P("@l", labId));
            int orderNo = ord == null ? 1 : Convert.ToInt32(ord);
            if (orderNo <= 1) return true;   // the very first lab is always open

            // find the lab just before this one and check it was passed
            object prevId = Db.GetValue("SELECT LabId FROM Labs WHERE OrderNo=@o", Db.P("@o", orderNo - 1));
            if (prevId == null) return true;
            return LabAssessmentPassed(kidId, Convert.ToInt32(prevId));
        }

        public static bool AllSessionsDone(int kidId, int labId)
        {
            int total = Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM Sessions WHERE LabId=@l", Db.P("@l", labId)));
            int done = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(DISTINCT p.SessionId) FROM Progress p JOIN Sessions s ON p.SessionId = s.SessionId " +
                "WHERE p.KidId=@k AND s.LabId=@l AND p.Status='completed'",
                Db.P("@k", kidId), Db.P("@l", labId)));
            return total > 0 && total == done;
        }

        public static bool AllLabsPassed(int kidId)
        {
            int total = Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM Labs"));
            int passed = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM Progress p JOIN Quizzes q ON p.QuizId = q.QuizId " +
                "WHERE p.KidId=@k AND q.IsLabAssessment=1 AND p.Status='passed'",
                Db.P("@k", kidId)));
            return total > 0 && passed >= total;
        }

        // ---------------- admin per-kid unlocks ----------------

        // has an admin unlocked this exact session just for this kid?
        public static bool HasSessionOverride(int kidId, int sessionId)
        {
            object o = Db.GetValue("SELECT COUNT(*) FROM KidUnlocks WHERE KidId=@k AND SessionId=@s",
                Db.P("@k", kidId), Db.P("@s", sessionId));
            return Convert.ToInt32(o) > 0;
        }

        // can this kid open this session right now?
        public static bool CanKidOpenSession(int kidId, int sessionId)
        {
            // an admin override always wins
            if (HasSessionOverride(kidId, sessionId)) return true;

            DataTable s = Db.GetTable("SELECT LabId, LockedByAdmin FROM Sessions WHERE SessionId=@s",
                Db.P("@s", sessionId));
            if (s.Rows.Count == 0) return false;

            if (Convert.ToBoolean(s.Rows[0]["LockedByAdmin"])) return false;
            return IsLabUnlocked(kidId, Convert.ToInt32(s.Rows[0]["LabId"]));
        }

        // does the kid have at least one admin-unlocked session inside this lab?
        public static bool KidHasOverrideInLab(int kidId, int labId)
        {
            object o = Db.GetValue(
                "SELECT COUNT(*) FROM KidUnlocks u JOIN Sessions s ON u.SessionId = s.SessionId " +
                "WHERE u.KidId=@k AND s.LabId=@l",
                Db.P("@k", kidId), Db.P("@l", labId));
            return Convert.ToInt32(o) > 0;
        }

        // ---------------- writing progress ----------------

        public static void CompleteSession(int kidId, int sessionId)
        {
            if (!IsSessionDone(kidId, sessionId))
            {
                Db.Run("INSERT INTO Progress (KidId, SessionId, Status) VALUES (@k,@s,'completed')",
                    Db.P("@k", kidId), Db.P("@s", sessionId));
                AddPoints(kidId, SessionPoints);
            }
            UpdateStreak(kidId);
            CheckBadges(kidId);
        }

        public static void RecordQuiz(int kidId, int quizId, int score, bool passed)
        {
            Db.Run("INSERT INTO Progress (KidId, QuizId, Status, QuizScore) VALUES (@k,@q,@st,@sc)",
                Db.P("@k", kidId), Db.P("@q", quizId),
                Db.P("@st", passed ? "passed" : "failed"), Db.P("@sc", score));

            if (passed)
            {
                AddPoints(kidId, QuizPassPoints);
                if (score >= 100) AddPoints(kidId, PerfectBonus);   // perfect score bonus
            }
            UpdateStreak(kidId);
            CheckBadges(kidId);
        }

        // ---------------- badges ----------------
        // Every badge has a small "condition code". We look at them all and add
        // any new ones the kid has just earned.
        public static void CheckBadges(int kidId)
        {
            DataTable badges = Db.GetTable("SELECT BadgeId, UnlockCondition FROM Badges");
            foreach (DataRow b in badges.Rows)
            {
                int badgeId = Convert.ToInt32(b["BadgeId"]);
                string cond = b["UnlockCondition"].ToString();

                if (HasBadge(kidId, badgeId)) continue;   // already has this one

                bool earned = false;

                if (cond == "LAB_1") earned = LabAssessmentPassed(kidId, 1);
                else if (cond == "LAB_2") earned = LabAssessmentPassed(kidId, 2);
                else if (cond == "LAB_3") earned = LabAssessmentPassed(kidId, 3);
                else if (cond == "ALL_LABS") earned = AllLabsPassed(kidId);
                else if (cond == "PERFECT_QUIZ")
                    earned = Convert.ToInt32(Db.GetValue(
                        "SELECT COUNT(*) FROM Progress WHERE KidId=@k AND QuizScore=100", Db.P("@k", kidId))) > 0;
                else if (cond == "FIRST_DISH")
                    earned = Convert.ToInt32(Db.GetValue(
                        "SELECT COUNT(*) FROM DishSubmissions WHERE KidId=@k", Db.P("@k", kidId))) > 0;
                else if (cond == "STREAK_3")
                {
                    object o = Db.GetValue("SELECT StreakDays FROM Users WHERE UserId=@k", Db.P("@k", kidId));
                    earned = o != null && Convert.ToInt32(o) >= 3;
                }

                if (earned)
                {
                    Db.Run("INSERT INTO UserBadges (UserId, BadgeId) VALUES (@u,@b)",
                        Db.P("@u", kidId), Db.P("@b", badgeId));
                }
            }
        }

        public static bool HasBadge(int kidId, int badgeId)
        {
            object o = Db.GetValue("SELECT COUNT(*) FROM UserBadges WHERE UserId=@u AND BadgeId=@b",
                Db.P("@u", kidId), Db.P("@b", badgeId));
            return Convert.ToInt32(o) > 0;
        }
    }
}
