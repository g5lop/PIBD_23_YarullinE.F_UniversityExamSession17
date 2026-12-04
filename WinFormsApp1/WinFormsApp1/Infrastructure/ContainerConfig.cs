using Autofac;
using WinFormsApp1.Data;
using WinFormsApp1.Forms;
using WinFormsApp1.Repositories.Database; // Подключаем новые репозитории
using WinFormsApp1.Repositories.DataBase;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Infrastructure
{
    public static class ContainerConfig
    {
        public static IContainer Configure()
        {
            var builder = new ContainerBuilder();

            // 1. РЕГИСТРИРУЕМ БАЗУ ДАННЫХ (AppDbContext)
            builder.RegisterType<AppDbContext>().AsSelf().InstancePerDependency();

            // 2. РЕГИСТРИРУЕМ РЕАЛЬНЫЕ РЕПОЗИТОРИИ (вместо Stubs)
            builder.RegisterType<FacultyRepository>().As<IFacultyRepository>().InstancePerDependency();
            builder.RegisterType<DisciplineRepository>().As<IDisciplineRepository>().InstancePerDependency();
            builder.RegisterType<StudentGroupRepository>().As<IStudentGroupRepository>().InstancePerDependency();
            builder.RegisterType<StudentRepository>().As<IStudentRepository>().InstancePerDependency();
            builder.RegisterType<ExamResultRepository>().As<IExamResultRepository>().InstancePerDependency();

            // 3. РЕГИСТРИРУЕМ ФОРМЫ (как было в 1 лабе)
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

            return builder.Build();
        }
    }
}