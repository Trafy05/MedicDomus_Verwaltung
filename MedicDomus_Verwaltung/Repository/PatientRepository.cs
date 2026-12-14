using System.Data;
using MedicDomus_Verwaltung.Models;
using MySql.Data.MySqlClient;

namespace MedicDomus_Verwaltung.Repository;

public static class PatientRepository
{
    public static async Task<ResultDto> SelectPatients(MySqlCommand command)
    {
        List<Patient> patients = new List<Patient>();
        try
        {
            command.CommandText = @"SELECT * FROM patient";

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var patient = new Patient
                    {
                        PatientenNr = reader.GetInt32(nameof(Patient.PatientenNr)),
                        ArztNr = reader.GetInt32(nameof(Patient.ArztNr)),
                        Nachname = reader.GetString(nameof(Patient.Nachname)),
                        Vorname = reader.GetString(nameof(Patient.Vorname)),
                        Adresse = reader.GetString(nameof(Patient.Adresse)),
                        HausNr = reader.GetString(nameof(Patient.HausNr)),
                        Postleitzahl = reader.GetString(nameof(Patient.Postleitzahl)),
                        Ort = reader.GetString(nameof(Patient.Ort)),
                    };
            
                    patients.Add(patient);
                }
            }
            Console.WriteLine("Successful output of {0} row(s)", patients.Count);
            return Result.Success(200, model: patients);
        }
        
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }

    public static async Task<ResultDto> SelectPatient(MySqlCommand command, int patientenNr)
    {
        try
        {
            command.CommandText = @"SELECT * FROM patient WHERE PatientenNr = @patientenNr";
            command.Parameters.AddWithValue("@patientenNr", patientenNr);
        
            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    var patient = new Patient
                    {
                        PatientenNr = reader.GetInt32(nameof(Patient.PatientenNr)),
                        ArztNr = reader.GetInt32(nameof(Patient.ArztNr)),
                        Nachname = reader.GetString(nameof(Patient.Nachname)),
                        Vorname = reader.GetString(nameof(Patient.Vorname)),
                        Adresse = reader.GetString(nameof(Patient.Adresse)),
                        HausNr = reader.GetString(nameof(Patient.HausNr)),
                        Postleitzahl = reader.GetString(nameof(Patient.Postleitzahl)),
                        Ort = reader.GetString(nameof(Patient.Ort)),
                    };

                    return Result.Success(200, model: patient);
                }

                return Result.UnSuccess(404, "Patient not found");
            }
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
        
    }

    public static async Task<ResultDto> InsertPatient(MySqlCommand command, Patient patient)
    {
        try
        {
            command.CommandText =
                @"INSERT INTO patient VALUES (@patientenNr, @arztNr, @nachname, @vorname, @adresse, @hausNr, @plz, @ort)";
            
            command.Parameters.AddWithValue("@patientenNr", patient.PatientenNr);
            command.Parameters.AddWithValue("@arztNr", patient.ArztNr);
            command.Parameters.AddWithValue("@nachname", patient.Nachname);
            command.Parameters.AddWithValue("@vorname", patient.Vorname);
            command.Parameters.AddWithValue("@adresse", patient.Adresse);
            command.Parameters.AddWithValue("@hausNr", patient.HausNr);
            command.Parameters.AddWithValue("@plz", patient.Postleitzahl);
            command.Parameters.AddWithValue("@ort", patient.Ort);
            
            int rowsAffected = await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Inserted {rowsAffected} row(s).");
            return Result.Success(201);
        }
        catch (Exception e)
        {
            return Result.UnSuccess(500, e.Message);
        }
    }
}