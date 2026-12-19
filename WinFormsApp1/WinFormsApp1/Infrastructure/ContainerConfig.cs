using Autofac;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;
using WinFormsApp1.Data;
using WinFormsApp1.Forms;
using WinFormsApp1.Reports;
using WinFormsApp1.Repositories.Database; 
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Infrastructure
{
    public static class ContainerConfig
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            builder.RegisterType<AppDbContext>().AsSelf().InstancePerDependency();

            builder.RegisterType<FacultyRepository>().As<IFacultyRepository>().InstancePerDependency();
            builder.RegisterType<DisciplineRepository>().As<IDisciplineRepository>().InstancePerDependency();
            builder.RegisterType<StudentGroupRepository>().As<IStudentGroupRepository>().InstancePerDependency();
            builder.RegisterType<StudentRepository>().As<IStudentRepository>().InstancePerDependency();
            builder.RegisterType<ExamResultRepository>().As<IExamResultRepository>().InstancePerDependency();

            builder.RegisterType<MainForm>().AsSelf();
            builder.RegisterType<FacultyListForm>().AsSelf();
            builder.RegisterType<FacultyEditForm>().AsSelf();
            builder.RegisterType<DisciplineListForm>().AsSelf();
            builder.RegisterType<DisciplineEditForm>().AsSelf();
            builder.RegisterType<GroupListForm>().AsSelf();
            builder.RegisterType<GroupEditForm>().AsSelf();
            builder.RegisterType<StudentListForm>().AsSelf();
            builder.RegisterType<StudentEditForm>().AsSelf();
            builder.RegisterType<ExamResultListForm>().AsSelf();
            builder.RegisterType<ExamResultEditForm>().AsSelf();

            var loggerFactory = new SerilogLoggerFactory(Log.Logger);
            builder.RegisterInstance(loggerFactory).As<ILoggerFactory>().SingleInstance();
            builder.RegisterGeneric(typeof(Logger<>)).As(typeof(ILogger<>)).SingleInstance();

            builder.RegisterType<DirectoryReport>().AsSelf();
            builder.RegisterType<FormDirectoryReport>().AsSelf();

            builder.RegisterType<ExamReport>().AsSelf();
            builder.RegisterType<FormExamReport>().AsSelf();

            builder.RegisterType<GradeDistributionReport>().AsSelf();
            builder.RegisterType<FormGradeReport>().AsSelf();

            return builder.Build();
        }
    }
}