using System.Data;
using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
using MySql.Data.MySqlClient;

namespace MedicDomus_Verwaltung.Repository;

public static class BehandlungsRepository
{
    public static async Task<ResultDto> SelectBehandlungen(MySqlCommand command)
    {
        List<Behandlung> behandlungen = new List<Behandlung>();
        try
        {
            command.CommandText = """
                                  SELECT * 
                                  FROM behandlung
                                  """;

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var behandlung = new Behandlung
                    {
                        BehandlungsNr = reader.GetInt32(nameof(Behandlung.BehandlungsNr)),
                        PatientenNr = reader.GetInt32(nameof(Behandlung.PatientenNr)),
                        LeistungsNr = reader.GetInt32(nameof(Behandlung.LeistungsNr)),
                        Datum = DateOnly.FromDateTime(reader.GetDateTime(nameof(Behandlung.Datum))),
                        Preis = reader.GetDecimal(nameof(Behandlung.Preis))
                    };
            
                    behandlungen.Add(behandlung);
                }
            }
            Console.WriteLine("Successful output of {0} row(s)", behandlungen.Count);
            return Result.Success(200, model: behandlungen);
        }
        
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> SelectBehandlung(MySqlCommand command, int behandlungsNr)
    {
        try
        {
            command.CommandText = """
                                  SELECT * 
                                  FROM behandlung 
                                  WHERE BehandlungsNr = @behandlungsNr
                                  """;
            command.Parameters.AddWithValue("@behandlungsNr", behandlungsNr);
        
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var behandlung = new Behandlung
                    {
                        BehandlungsNr = reader.GetInt32(nameof(Behandlung.BehandlungsNr)),
                        PatientenNr = reader.GetInt32(nameof(Behandlung.PatientenNr)),
                        LeistungsNr = reader.GetInt32(nameof(Behandlung.LeistungsNr)),
                        Datum = DateOnly.FromDateTime(reader.GetDateTime(nameof(Behandlung.Datum))),
                        Preis = reader.GetDecimal(nameof(Behandlung.Preis))
                    };

                    return Result.Success(200, model: behandlung);
                }

                return Result.UnSuccess(404, "Behandlung not found");
            }
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }

    public static async Task<ResultDto> InsertBehandlung(MySqlCommand command, BehandlungDto behandlung)
    {
        try
        {
            command.CommandText =
                """
                INSERT INTO behandlung (patientenNr, leistungsNr, datum, preis)
                VALUES (@patientenNr, @leistungsNr, @datum, @preis)
                """;
            
            command.Parameters.AddWithValue("@patientenNr", behandlung.PatientenNr);
            command.Parameters.AddWithValue("@leistungsNr", behandlung.LeistungsNr);
            command.Parameters.AddWithValue("@datum", behandlung.Datum);
            command.Parameters.AddWithValue("@preis", behandlung.Preis);
            
            int rowsAffected = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Inserted {rowsAffected} row(s).");
            return Result.Success(201);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> UpdateBehandlung(MySqlCommand command, Behandlung behandlung)
    {
        try
        {
            command.CommandText = """
                                  UPDATE behandlung 
                                  SET patientenNr = @patientenNr, leistungsNr = @leistungsNr, datum = @datum, preis = @preis 
                                  WHERE behandlungsNr = @behandlungsNr
                                  """;
            command.Parameters.AddWithValue("@behandlungsNr", behandlung.BehandlungsNr);
            command.Parameters.AddWithValue("@patientenNr", behandlung.PatientenNr);
            command.Parameters.AddWithValue("@leistungsNr", behandlung.LeistungsNr);
            command.Parameters.AddWithValue("@datum", behandlung.Datum);
            command.Parameters.AddWithValue("@preis", behandlung.Preis);

            int rowsAffect = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Updated {rowsAffect} row(s).");
            return Result.Success(200, model: behandlung);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> RemoveBehandlung(MySqlCommand command, int behandlungsNr)
    {
        try
        {
            command.CommandText = """
                                  DELETE FROM behandlung 
                                  WHERE behandlungsNr = @behandlungsNr
                                  """;
            command.Parameters.AddWithValue("@behandlungsNr", behandlungsNr);

            int rowsAffected = await command.ExecuteNonQueryAsync();
            if (rowsAffected == 0) return Result.UnSuccess(404, "Behandlung not found");
            Console.WriteLine($"Removed {rowsAffected} row(s).");
            return Result.Success(204);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }
}