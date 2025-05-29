using Microsoft.Data.SqlClient;
using Models;
using RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MSSQL
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly SqlConnection _dbConnection;

        public ScheduleRepository(SqlConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<long> CreateScheduleWithExercisesAsync(Schedule schedule, List<ScheduleExercise> scheduleExercises)
        {
            await _dbConnection.OpenAsync();

            var transaction = await _dbConnection.BeginTransactionAsync();

            try
            {
                string insertScheduleSql = @"
                    INSERT INTO Schedules (user_id, name, created_at)
                    VALUES (@UserId, @Name, @CreatedAt);
                    SELECT SCOPE_IDENTITY();
                ";

                using var scheduleCmd = new SqlCommand(insertScheduleSql, _dbConnection, (SqlTransaction)transaction);
                scheduleCmd.Parameters.AddWithValue("@UserId", schedule.User_id);
                scheduleCmd.Parameters.AddWithValue("@Name", schedule.Name);
                scheduleCmd.Parameters.AddWithValue("@CreatedAt", schedule.created_at);

                var scheduleIdObj = await scheduleCmd.ExecuteScalarAsync();
                long scheduleId = Convert.ToInt64(scheduleIdObj);

                string insertScheduleExerciseSql = @"
                    INSERT INTO Schedule_Exercises (schedule_id, exercise_id, sets)
                    VALUES (@ScheduleId, @ExerciseId, @Sets);
                ";

                foreach (var se in scheduleExercises)
                {
                    using var seCmd = new SqlCommand(insertScheduleExerciseSql, _dbConnection, (SqlTransaction)transaction);
                    seCmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                    seCmd.Parameters.AddWithValue("@ExerciseId", se.Exercise_Id);
                    seCmd.Parameters.AddWithValue("@Sets", se.Sets);
                    await seCmd.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();

                return scheduleId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            finally
            {
                await _dbConnection.CloseAsync();
            }
        }
    }
}
