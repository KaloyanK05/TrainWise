using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainWise.Helpers
{
    public static class AppConstants
    {
        public const string UserIdClaimType = "UserId";

        public static class Messages
        {
            public const string AuthError = "User is not authenticated.";
            public const string UserIdErrorMessage = "User ID not found or invalid.";
            public const string InvalidUserId = "User ID not found or invalid.";
            public const string CreateExerciseError = "An error occurred while creating the exercise.";
            public const string CreateScheduleError = "An error occurred while creating the schedule.";
            public const string NoExercisesSelected = "Please add at least one exercise before creating a schedule.";
            public const string LoadExercisesError = "An error occurred while loading exercises.";
            public const string InvalidLogin = "Invalid username or password.";
            public const string LoginDatabaseError = "An error occurred during login. Please try again later.";
            public const string LoginUnexpectedError = "An unexpected error occurred. Please try again later.";
            public const string PasswordsDoNotMatch = "Passwords do not match.";
            public const string SignupFailed = "Username or Email already exists, or registration failed.";
        }

        public static class Logs
        {
            public const string ScheduleCreationError = "Error creating schedule.";
            public const string ExerciseLoadError = "Failed to load exercises.";
            public const string LoginDatabaseError = "Database error during login for user {Username}";
            public const string LoginUnexpectedError = "Unexpected error during login for user {Username}";
        }

        public static class Pages
        {
            public const string CreateExercise = "CreateExercise";
            public const string Home = "/Home";
            public const string Login = "/Login";
        }

        public static class SessionKeys
        {
            public const string SavedScheduleExercises = "SavedScheduleExercises";
            public const string ScheduleExercises = "ScheduleExercises";
        }

        public static class Auth
        {
            public const string CookieScheme = "MyCookieAuth"; 
        }
    }
}

