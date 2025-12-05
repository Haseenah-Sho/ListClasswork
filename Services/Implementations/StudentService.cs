using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abc.Context;
using Abc.Dto;
using Abc.Models.Entities;
using Abc.Repositories.DbImplementation;
using Abc.Repositories.Interfaces;
using Abc.Services.Interfaces;

namespace Abc.Services.Implementations
{
    public class StudentService : IStudentService
    {
        IGuardianRepository guardianRepository = new GuardianDbRepository();
        IStudentRepository studentRepository= new StudentDbRepository();
        public RegisterStudentResponse? RegisterStudent(RegisterStudentRequest request)
        {
            var currentUserEmail = AbcContext.CurrentUserEmail;
            var guardian = guardianRepository.GetGuardian(currentUserEmail);
            Student student = new Student(guardian.Id,request.Name,request.Basic,currentUserEmail);
            studentRepository.Add(student);

            return new RegisterStudentResponse(student.Id,student.Name,guardian.Name,student.Basic);
        }
    }
}