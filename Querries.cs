using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Abc
{
    public class Querries
    {
        public const string schema = "create schema if not exists studentapp";
        public const string usertable = "create table if not exists users(Id int auto_increment, Email varchar(50) unique, Password varchar(50) not null, Role varchar(50) not null,CreatedBy varchar(50), DateCreated datetime, IsDeleted tinyint, primary key(id) );";
        public const string guardiantable = "create table if not exists guardians(Id int auto_increment,Name varchar(50), Email varchar(50) unique,CreatedBy varchar(50), DateCreated datetime, IsDeleted tinyint, primary key(id) );";
        public const string studenttable = "create table if not exists students(Id int auto_increment, GuardianId int, Name varchar(50), Basic varchar(50) not null, CreatedBy varchar(50), DateCreated datetime, IsDeleted tinyint, primary key(id), foreign key(GuardianId) references guardians(Id) );";
    }
}