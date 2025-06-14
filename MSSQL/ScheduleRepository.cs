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
        private readonly string _connectionString;

        public ScheduleRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<long> CreateScheduleWithExercisesAsync(Schedule schedule, List<ScheduleExercise> scheduleExercises)
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string insertScheduleSql = @"
                    INSERT INTO Schedules (user_id, name, created_at)
                    VALUES (@UserId, @Name, @CreatedAt);
                    SELECT SCOPE_IDENTITY();
                ";

                await using (var scheduleCmd = new SqlCommand(insertScheduleSql, connection, transaction))
                {
                    scheduleCmd.Parameters.AddWithValue("@UserId", schedule.UserId);
                    scheduleCmd.Parameters.AddWithValue("@Name", schedule.Name);
                    scheduleCmd.Parameters.AddWithValue("@CreatedAt", schedule.CreatedAt);

                    var scheduleIdObj = await scheduleCmd.ExecuteScalarAsync();
                    long scheduleId = Convert.ToInt64(scheduleIdObj);

                    string insertScheduleExerciseSql = @"
                        INSERT INTO Schedule_Exercises (schedule_id, exercise_id, sets)
                        VALUES (@ScheduleId, @ExerciseId, @Sets);
                    ";

                    foreach (var se in scheduleExercises)
                    {
                        await using var seCmd = new SqlCommand(insertScheduleExerciseSql, connection, transaction);
                        seCmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                        seCmd.Parameters.AddWithValue("@ExerciseId", se.ExerciseId);
                        seCmd.Parameters.AddWithValue("@Sets", se.Sets);
                        await seCmd.ExecuteNonQueryAsync();
                    }

                    await transaction.CommitAsync();
                    return scheduleId;
                }
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
