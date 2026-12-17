using System.Data;
using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
using MySql.Data.MySqlClient;

namespace MedicDomus_Verwaltung.Repository;

public static class ArztRepository
{
    public static async Task<ResultDto> SelectAerzte(MySqlCommand command)
    {
        List<Arzt> aerzte = new List<Arzt>();
        try
        {
            command.CommandText = """
                                  SELECT * 
                                  FROM arzt
                                  """;

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var arzt = new Models.Arzt
                    {
                        ArztNr = reader.GetInt32(nameof(Arzt.ArztNr)),
                        ArztName = reader.GetString(nameof(Arzt.ArztName)),
                        ArztFaktor = reader.GetDecimal(nameof(Arzt.ArztFaktor))
                    };
            
                    aerzte.Add(arzt);
                }
            }
            Console.WriteLine("Successful output of {0} row(s)", aerzte.Count);
            return Result.Success(200, model: aerzte);
        }
        
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> SelectArzt(MySqlCommand command, int arztNr)
    {
        try
        {
            command.CommandText = """
                                  SELECT * 
                                  FROM arzt 
                                  WHERE ArztNr = @arztNr
                                  """;
            command.Parameters.AddWithValue("@arztNr", arztNr);
        
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var arzt = new Models.Arzt
                    {
                        ArztNr = reader.GetInt32(nameof(Arzt.ArztNr)),
                        ArztName = reader.GetString(nameof(Arzt.ArztName)),
                        ArztFaktor = reader.GetDecimal(nameof(Arzt.ArztFaktor))
                    };

                    return Result.Success(200, model: arzt);
                }

                return Result.UnSuccess(404, "Arzt not found");
            }
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }

    public static async Task<ResultDto> InsertArzt(MySqlCommand command, ArztDto arzt)
    {
        try
        {
            command.CommandText =
                """
                INSERT INTO arzt (arztName, arztFaktor)
                VALUES (@arztName, @arztFaktor)
                """;
            
            command.Parameters.AddWithValue("@arztName", arzt.ArztName);
            command.Parameters.AddWithValue("@arztFaktor", arzt.ArztFaktor);
            
            int rowsAffected = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Inserted {rowsAffected} row(s).");
            return Result.Success(201);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> UpdateArzt(MySqlCommand command, Arzt arzt)
    {
        try
        {
            command.CommandText = """
                                  UPDATE patient 
                                  SET arztName = @arztName, arztFaktor = @arztFaktor 
                                  WHERE arztNr = @arztNr
                                  """;
            command.Parameters.AddWithValue("@arztName", arzt.ArztName);
            command.Parameters.AddWithValue("@arztFaktor", arzt.ArztFaktor);
            command.Parameters.AddWithValue("@arztNr", arzt.ArztNr);

            int rowsAffect = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Updated {rowsAffect} row(s).");
            return Result.Success(200, model: arzt);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> RemoveArzt(MySqlCommand command, int arztNr)
    {
        try
        {
            command.CommandText = """
                                  DELETE FROM arzt 
                                  WHERE arztNr = @arztNr
                                  """;
            command.Parameters.AddWithValue("@arztNr", arztNr);

            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected == 0) return Result.UnSuccess(404, "Patient not found");
            Console.WriteLine($"Removed {rowsAffected} row(s).");
            return Result.Success(204);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }
}