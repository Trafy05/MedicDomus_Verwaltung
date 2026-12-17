using System.Data;
using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
using MySql.Data.MySqlClient;

namespace MedicDomus_Verwaltung.Repository;

public static class LeistungsRepository
{
    public static async Task<ResultDto> SelectLeistungen(MySqlCommand command)
    {
        List<Leistung> leistungen = new List<Leistung>();
        try
        {
            command.CommandText = """
                                  SELECT * 
                                  FROM leistung
                                  """;

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var leistung = new Leistung
                    {
                        LeistungsNr = reader.GetInt32(nameof(Leistung.LeistungsNr)),
                        Bezeichnung = reader.GetString(nameof(Leistung.Bezeichnung)),
                        Abrechenbar = reader.GetBoolean(nameof(Leistung.Abrechenbar))
                    };
            
                    leistungen.Add(leistung);
                }
            }
            Console.WriteLine("Successful output of {0} row(s)", leistungen.Count);
            return Result.Success(200, model: leistungen);
        }
        
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> SelectLeistung(MySqlCommand command, int leistungsNr)
    {
        try
        {
            command.CommandText = """
                                  SELECT * 
                                  FROM leistung 
                                  WHERE LeistungsNr = @leistungsNr
                                  """;
            command.Parameters.AddWithValue("@leistungsNr", leistungsNr);
        
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var leistung = new Leistung
                    {
                        LeistungsNr = reader.GetInt32(nameof(Leistung.LeistungsNr)),
                        Bezeichnung = reader.GetString(nameof(Leistung.Bezeichnung)),
                        Abrechenbar = reader.GetBoolean(nameof(Leistung.Abrechenbar))
                    };

                    return Result.Success(200, model: leistung);
                }

                return Result.UnSuccess(404, "Leistung not found");
            }
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }

    public static async Task<ResultDto> InsertLeistung(MySqlCommand command, LeistungDto leistung)
    {
        try
        {
            command.CommandText =
                """
                INSERT INTO leistung (bezeichnung, abrechenbar)
                VALUES (@bezeichnung, @abrechenbar)
                """;
            
            command.Parameters.AddWithValue("@bezeichnung", leistung.Bezeichnung);
            command.Parameters.AddWithValue("@abrechenbar", leistung.Abrechenbar);
            
            int rowsAffected = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Inserted {rowsAffected} row(s).");
            return Result.Success(201);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> UpdateLeistung(MySqlCommand command, Leistung leistung)
    {
        try
        {
            command.CommandText = """
                                  UPDATE leistung 
                                  SET bezeichnung = @bezeichnung, abrechenbar = @abrechenbar 
                                  WHERE leistungsNr = @leistungsNr
                                  """;
            command.Parameters.AddWithValue("@bezeichnung", leistung.Bezeichnung);
            command.Parameters.AddWithValue("@abrechenbar", leistung.Abrechenbar);
            command.Parameters.AddWithValue("@leistungsNr", leistung.LeistungsNr);
            

            int rowsAffect = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Updated {rowsAffect} row(s).");
            return Result.Success(200, model: leistung);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> RemoveLeistung(MySqlCommand command, int leistungsNr)
    {
        try
        {
            command.CommandText = """
                                  DELETE FROM leistung 
                                  WHERE leistungsNr = @leistungsNr
                                  """;
            command.Parameters.AddWithValue("@leistungsNr", leistungsNr);

            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected == 0) return Result.UnSuccess(404, "Leistung not found");
            Console.WriteLine($"Removed {rowsAffected} row(s).");
            return Result.Success(204);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }
}