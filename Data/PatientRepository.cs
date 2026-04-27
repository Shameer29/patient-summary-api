using PatientSummaryApi.Models;
namespace PatientSummaryApi.Data;
public class PatientRepository
{
    private readonly List<Patient> _patients = new()
    {
        new Patient{Id=1,NHSNumber="1111111111",Name="Shameer Basheer",DateOfBirth=new DateTime(2000,5,10),GPPractice="Liverpool Central GP"},
        new Patient{Id=2,NHSNumber="2222222222",Name="Shami1",DateOfBirth=new DateTime(2000,8,22),GPPractice="London Health Clinic"},
        new Patient{Id=3,NHSNumber="3333333333",Name="Shami2",DateOfBirth=new DateTime(1978,2,14),GPPractice="Manchester Family Practice"},
        new Patient{Id=4,NHSNumber="4444444444",Name="Shami3",DateOfBirth=new DateTime(2001,12,1),GPPractice="Newcastle GP Centre"},
        new Patient{Id=5,NHSNumber="5555555555",Name="Shami4",DateOfBirth=new DateTime(1969,7,30),GPPractice="Leeds Medical Group"}
    };
    public Patient? GetById(int id)=>_patients.FirstOrDefault(x=>x.Id==id);
}