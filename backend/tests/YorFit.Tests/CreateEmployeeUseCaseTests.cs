using Moq;
using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Employees.Commands.CreateEmployee;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class CreateEmployeeUseCaseTests
{
    [Fact]
    public async Task Handle_CreaPersonaUsuarioYEmpleadoEnUnaOperacion()
    {
        var branch = Branch.Crear(
            "Sede UTC",
            "UTC",
            "Etc/UTC",
            Address.Crear("Street 1", null, "District", "Province", null, "Country"),
            Phone.Crear("5551234567", "+1"));
        var role = Role.Crear(RoleNames.Entrenador, "Entrenador");
        Person? savedPerson = null;
        User? savedUser = null;
        Employee? savedEmployee = null;

        var employeeRepository = new Mock<IEmployeeRepository>();
        employeeRepository
            .Setup(repository => repository.AgregarRegistroCompleto(
                It.IsAny<Person>(),
                It.IsAny<User>(),
                It.IsAny<Employee>()))
            .Callback<Person, User, Employee>((person, user, employee) =>
            {
                savedPerson = person;
                savedUser = user;
                savedEmployee = employee;
            })
            .Returns(Task.CompletedTask);

        var userRepository = new Mock<IUserRepository>();
        userRepository
            .Setup(repository => repository.ExisteNombreUsuario("entrenador1", null))
            .ReturnsAsync(false);
        userRepository
            .Setup(repository => repository.ExisteEmail("entrenador@example.com", null))
            .ReturnsAsync(false);
        var branchRepository = new Mock<IBranchRepository>();
        branchRepository.Setup(repository => repository.ObtenerPorId(branch.Id)).ReturnsAsync(branch);
        var roleRepository = new Mock<IRoleRepository>();
        roleRepository.Setup(repository => repository.ObtenerPorId(role.Id)).ReturnsAsync(role);

        var useCase = new CreateEmployeeUseCase(
            employeeRepository.Object,
            userRepository.Object,
            branchRepository.Object,
            roleRepository.Object);

        var employeeId = await useCase.Handle(new CreateEmployeeCommand(
            new CreateEmployeePersonCommand(
                "Ana",
                "Ejemplo",
                IdentityDocumentType.Dni,
                "12345678",
                "+51",
                "999999999",
                "Av. Principal 123",
                null,
                "Lima",
                "Lima",
                null,
                "Peru",
                new DateOnly(1995, 5, 10)),
            "Entrenador",
            2500m,
            "PEN",
            new DateOnly(2026, 12, 1),
            new CreateEmployeeUserCommand(
                branch.Id,
                role.Id,
                "entrenador1",
                "entrenador@example.com",
                "hashed-password",
                true)));

        Assert.NotNull(savedPerson);
        Assert.NotNull(savedUser);
        Assert.NotNull(savedEmployee);
        Assert.Equal(employeeId, savedEmployee!.Id);
        Assert.Equal(savedPerson!.Id, savedUser!.IdPersona);
        Assert.Equal(savedPerson.Id, savedEmployee.IdPersona);
        Assert.Equal(role.Id, savedUser.IdRol);
        employeeRepository.Verify(repository => repository.AgregarRegistroCompleto(
            It.IsAny<Person>(),
            It.IsAny<User>(),
            It.IsAny<Employee>()), Times.Once);
    }
}
