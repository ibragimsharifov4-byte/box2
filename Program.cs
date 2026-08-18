
using Domain.Entities;
using Infrastructure.Servise;
using Infrastructure.Servises;

var patient1 = new Patient
{
    Id = 1,
    FullName = "Alijon"
};

var patient2 = new Patient
{
    Id = 2,
    FullName = "Valijon"
};

var patient3 = new Patient
{
    Id = 3,
    FullName = "Ahmad"
};

var pSerise = new PatientServise();
pSerise.CreatePatient(patient1);
pSerise.CreatePatient(patient2);
pSerise.CreatePatient(patient3);

var patients = pSerise.GetPatientById(1);
foreach (var patient in patients)
{
    Console.WriteLine($"Id: {patient.Id}");
    Console.WriteLine($"Fullname: {patient.FullName}"); 
}
var PatientForUpdate = new Patient()
{
    Id = 1,
    FullName = "Aziz",
};
pSerise.Update(PatientForUpdate);
foreach (var patient in patients)
{
    Console.WriteLine($"Id: {patient.Id}");
    Console.WriteLine($"Fullname: {patient.FullName}"); 
}
pSerise.Delete(3);
foreach (var patient in patients)
{
    Console.WriteLine($"Id: {patient.Id}");
    Console.WriteLine($"Fullname: {patient.FullName}"); 
}
Console.WriteLine("=====DOCTORS====");
var doctor1 = new Doctor
{
    Id = 1234,
    DoctorName = "Hamid",
    Specialization = "Hirurg"
};
var doctor2 = new Doctor
{
    Id = 1233,
    DoctorName = "Olim",
    Specialization = "Dantist"
};
var docService = new DoctorService();
docService.CreateDoctor(doctor1);
docService.CreateDoctor(doctor2);

var doctors = docService.GetDoctorById(1234);
foreach (var doctor in doctors)
{
    Console.WriteLine($"Id: {doctor.Id}");
    Console.WriteLine($"Fullname: {doctor.DoctorName}"); 
    Console.WriteLine($"Specialization: {doctor.Specialization}");
}
var DoctorForUpdate = new Doctor()
{
    Id = 1223,
    DoctorName = "Tolib",
    Specialization = "Travmatolog"
};
docService.Update(DoctorForUpdate);
foreach (var doctor in doctors)
{
    Console.WriteLine($"Id: {doctor.Id}");
    Console.WriteLine($"Fullname: {doctor.DoctorName}"); 
    Console.WriteLine($"Specialization: {doctor.Specialization}");
}
docService.DeleteDoc(1233);
foreach (var doctor in doctors)
{
    Console.WriteLine($"Id: {doctor.Id}");
    Console.WriteLine($"Fullname: {doctor.DoctorName}"); 
    Console.WriteLine($"Specialization: {doctor.Specialization}");
}