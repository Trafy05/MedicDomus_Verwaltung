using MedicDomus_Verwaltung.Models;
using MedicDomus_Verwaltung.Models.Dtos;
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

    public async Task<ResultDto> PostPatient(PatientDto patient)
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
    
    #region Aerzte
    public async Task<ResultDto> GetAerzte()
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await ArztRepository.SelectAerzte(command);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> GetArzt(int arztNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await ArztRepository.SelectArzt(command, arztNr);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PostArzt(ArztDto arzt)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await ArztRepository.InsertArzt(command, arzt);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PutArzt(Arzt arzt)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await ArztRepository.UpdateArzt(command, arzt);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> DeleteArzt(int arztNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await ArztRepository.RemoveArzt(command, arztNr);
        await _connection.CloseAsync();
        return result;
    }
    
    #endregion
    
    #region Leistungen
    public async Task<ResultDto> GetLeistungen()
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await BehandlungsRepository.SelectBehandlungen(command);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> GetLeistung(int leistungsNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await LeistungsRepository.SelectLeistung(command, leistungsNr);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PostLeistung(LeistungDto leistung)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await LeistungsRepository.InsertLeistung(command, leistung);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PutLeistung(Leistung leistung)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await LeistungsRepository.UpdateLeistung(command, leistung);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> DeleteLeistung(int leistungsNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await LeistungsRepository.RemoveLeistung(command, leistungsNr);
        await _connection.CloseAsync();
        return result;
    }
    
    #endregion
    
    #region Behandlungen
    public async Task<ResultDto> GetBehandlungen()
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await BehandlungsRepository.SelectBehandlungen(command);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> GetBehandlung(int behandlungsNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await BehandlungsRepository.SelectBehandlung(command, behandlungsNr);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PostBehandlung(BehandlungDto behandlung)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await BehandlungsRepository.InsertBehandlung(command, behandlung);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> PutBehandlung(Behandlung behandlung)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await BehandlungsRepository.UpdateBehandlung(command, behandlung);
        await _connection.CloseAsync();
        return result;
    }

    public async Task<ResultDto> DeleteBehandlung(int behandlungsNr)
    {
        await _connection.OpenAsync();
        var command = new MySqlCommand();
        command.Connection = _connection;
        var result = await BehandlungsRepository.RemoveBehandlung(command, behandlungsNr);
        await _connection.CloseAsync();
        return result;
    }
    
    #endregion
}
