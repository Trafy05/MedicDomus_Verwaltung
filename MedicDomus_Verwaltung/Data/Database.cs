using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Repository;
using MySql.Data.MySqlClient;

namespace MedicDomus_Verwaltung.Data;

public class Database
{
    private readonly MySqlConnection _connection;
    public Database(string connectionString)
    {
        _connection = new MySqlConnection(connectionString);
    }
    
    #region Patients
    public async Task<ResultDto> GetPatients()
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await PatientRepository.SelectPatients(command);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> GetPatient(int patientenNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await PatientRepository.SelectPatient(command, patientenNr);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PostPatient(Patient patient)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await PatientRepository.InsertPatient(command, patient);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PutPatient(Patient patient)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await PatientRepository.UpdatePatient(command, patient);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> DeletePatient(int patientenNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await PatientRepository.RemovePatient(command, patientenNr);
        await _connection.CloseAsync();
        return result;
    }
    
    #endregion
}
