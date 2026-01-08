
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Film_FilmRentalStore_Main.Controllers;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.CustomerR;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Film_FilmRentalStore_Main.Tests.Controllers
{
    public class CustomerControllerTests
    {
        private readonly Mock<ICustomerRepository> _repo = new();
        private readonly Mock<IMapper> _mapper = new();

        private CustomerController CreateController(IValidator<CustomerDTO> validator) =>
            new CustomerController(_repo.Object, validator, _mapper.Object);

        private static CustomerDTO SampleDto() => new CustomerDTO
        {
            CustomerId = 1,
            StoreId = 2,
            FirstName = "Hameed",
            LastName = "Bheemanapati",
            Email = "hameed@example.com",
            AddressId = 10,
            Active = "Y",
            CreateDate = DateTime.UtcNow.AddDays(-1),
            LastUpdate = DateTime.UtcNow
        };

        /// <summary>
        /// Validator with a single rule for StoreId (>0) used by AssignStoreToCustomer tests.
        /// </summary>
        private static IValidator<CustomerDTO> MakeStoreIdOnlyValidator()
        {
            var v = new InlineValidator<CustomerDTO>();
            v.RuleFor(x => x.StoreId).GreaterThan(0);
            return v;
        }

        /// <summary>
        /// Validator with rules used by AddCustomer tests.
        /// Keep rules minimal to control validity in tests.
        /// </summary>
        private static IValidator<CustomerDTO> MakeBasicAddValidator(bool requireFirstName)
        {
            var v = new InlineValidator<CustomerDTO>();
            if (requireFirstName)
            {
                v.RuleFor(x => x.FirstName).NotEmpty().WithMessage("FirstName is required");
            }
            return v;
        }

        #region GET: api/customer
        [Fact]
        public async Task GetAllCustomers_ShouldReturnOk_WithList()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetAllCustomers()).ReturnsAsync(list);

            var result = await controller.GetAllCustomers();

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.StatusCode.Should().Be(200);
            ok.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetAllCustomers_ShouldReturnOk_WithEmptyList()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetAllCustomers()).ReturnsAsync(new List<CustomerDTO>());

            var result = await controller.GetAllCustomers();

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            (ok!.Value as IEnumerable<CustomerDTO>).Should().BeEmpty();
        }
        #endregion

        #region GET: lastname/{ln}
        [Fact]
        public async Task GetCustomersByLastName_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetCustomersByLastName("Doe")).ReturnsAsync(list);

            var result = await controller.GetCustomersByLastName("Doe");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetCustomersByLastName_ShouldThrow_WhenNotFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetCustomersByLastName("Unknown"))
                 .ReturnsAsync(new List<CustomerDTO>());

            Func<Task> act = async () => await controller.GetCustomersByLastName("Unknown");
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("*last name*Unknown*");
        }
        #endregion

        #region GET: firstname/{fn}
        [Fact]
        public async Task GetCustomersByFirstName_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetCustomersByFirstName("John")).ReturnsAsync(list);

            var result = await controller.GetCustomersByFirstName("John");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetCustomersByFirstName_ShouldThrow_WhenNotFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetCustomersByFirstName("Unknown"))
                 .ReturnsAsync(Enumerable.Empty<CustomerDTO>());

            Func<Task> act = async () => await controller.GetCustomersByFirstName("Unknown");
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("*first name*Unknown*");
        }
        #endregion

        #region GET: email/{email}
        [Fact]
        public async Task GetCustomerByEmail_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var dto = SampleDto();
            _repo.Setup(r => r.GetCustomerByEmail("a@b.com")).ReturnsAsync(dto);

            var result = await controller.GetCustomerByEmail("a@b.com");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(dto);
        }

        [Fact]
        public async Task GetCustomerByEmail_ShouldThrow_WhenInvalidOrNotFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            // invalid email format (no '@') → throws
            Func<Task> invalid = async () => await controller.GetCustomerByEmail("invalid");
            await invalid.Should().ThrowAsync<KeyNotFoundException>()
                         .WithMessage("*Invalid email foramt*"); // keep controller's exact typo

            // valid format but repo returns null → throws not found
            _repo.Setup(r => r.GetCustomerByEmail("x@y.com")).ReturnsAsync((CustomerDTO)null!);
            Func<Task> nf = async () => await controller.GetCustomerByEmail("x@y.com");
            await nf.Should().ThrowAsync<KeyNotFoundException>()
                    .WithMessage("*no customer found with email*");
        }
        #endregion

        #region GET: city/{city}
        [Fact]
        public async Task GetCustomersByCity_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetCustomersByCity("Hyderabad")).ReturnsAsync(list);

            var result = await controller.GetCustomersByCity("Hyderabad");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetCustomersByCity_ShouldThrow_WhenEmpty()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetCustomersByCity("Nowhere"))
                 .ReturnsAsync(new List<CustomerDTO>());

            Func<Task> act = async () => await controller.GetCustomersByCity("Nowhere");
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("*No customers found in the city*");
        }
        #endregion

        #region GET: country/{country}
        [Fact]
        public async Task GetCustomersByCountry_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetCustomersByCountry("India")).ReturnsAsync(list);

            var result = await controller.GetCustomersByCountry("India");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetCustomersByCountry_ShouldThrow_WhenEmpty()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetCustomersByCountry("Atlantis"))
                 .ReturnsAsync(Enumerable.Empty<CustomerDTO>());

            Func<Task> act = async () => await controller.GetCustomersByCountry("Atlantis");
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("*No customers found in the city*");
        }
        #endregion

        #region GET: active
        [Fact]
        public async Task GetActiveCustomers_ShouldReturnOk_WithList()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetActiveCustomers()).ReturnsAsync(list);

            var result = await controller.GetActiveCustomers();

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetActiveCustomers_ShouldReturnOk_WithEmpty()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetActiveCustomers()).ReturnsAsync(new List<CustomerDTO>());

            var result = await controller.GetActiveCustomers();

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            (ok!.Value as IEnumerable<CustomerDTO>).Should().BeEmpty();
        }
        #endregion

        #region GET: inactive
        [Fact]
        public async Task GetInactiveCustomers_ShouldReturnOk_WithList()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetInactiveCustomers()).ReturnsAsync(list);

            var result = await controller.GetInactiveCustomers();

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetInactiveCustomers_ShouldReturnOk_WithEmpty()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetInactiveCustomers()).ReturnsAsync(new List<CustomerDTO>());

            var result = await controller.GetInactiveCustomers();

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            (ok!.Value as IEnumerable<CustomerDTO>).Should().BeEmpty();
        }
        #endregion

        #region GET: phone/{phone}
        [Fact]
        public async Task GetCustomerByPhone_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var list = new List<CustomerDTO> { SampleDto() };
            _repo.Setup(r => r.GetCustomersByPhone("999")).ReturnsAsync(list);

            var result = await controller.GetCustomerByPhone("999");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeSameAs(list);
        }

        [Fact]
        public async Task GetCustomerByPhone_ShouldReturnNotFound_WhenEmpty()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.GetCustomersByPhone("000"))
                 .ReturnsAsync(new List<CustomerDTO>());

            var result = await controller.GetCustomerByPhone("000");

            var nf = result as NotFoundObjectResult;
            nf.Should().NotBeNull();
            nf!.Value.Should().Be("Customer not found");
        }
        #endregion

        #region POST: post
        [Fact]
        public async Task AddCustomer_ShouldReturnOk_WhenValid()
        {
            // Validator with no required rules → IsValid
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var dto = SampleDto();

            _mapper.Setup(m => m.Map<Customer>(dto))
                   .Returns(new Customer()); // domain entity stub

            _repo.Setup(r => r.AddCustomerAsync(It.IsAny<Customer>()))
                 .Returns(Task.CompletedTask);

            var result = await controller.AddCustomer(dto);

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be("Record Created Successfully");
        }

        [Fact]
        public async Task AddCustomer_ShouldThrowValidationException_WhenInvalid()
        {
            // Validator requires FirstName → invalid if empty
            var validator = MakeBasicAddValidator(requireFirstName: true);
            var controller = CreateController(validator);

            var dto = SampleDto();
            dto.FirstName = ""; // violate rule

            Func<Task> act = async () => await controller.AddCustomer(dto);
            await act.Should().ThrowAsync<ValidationException>();
        }
        #endregion

        #region PUT: {id}/address
        [Fact]
        public async Task AssignAddressToCustomer_ShouldReturnOk_WhenSuccess()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.AssignAddressToCustomer(1, 10)).ReturnsAsync(true);

            var result = await controller.AssignAddressToCustomer(1, 10);

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().BeEquivalentTo(new { message = "Address assigned successfully." });
        }

        [Fact]
        public async Task AssignAddressToCustomer_ShouldThrow_WhenNotFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            const int id = 1;
            const int addressId = 999;

            _repo.Setup(r => r.AssignAddressToCustomer(id, addressId)).ReturnsAsync(false);

            Func<Task> act = async () => await controller.AssignAddressToCustomer(id, addressId);
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("*customer ID*1*address ID*999*not found*"); // robust match
        }
        #endregion

        #region PUT: update/fn/{id}
        [Fact]
        public async Task UpdateCustomerFirstName_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var updated = SampleDto();
            _repo.Setup(r => r.UpdateCustomerFirstName(1, "New"))
                 .ReturnsAsync(updated);

            var result = await controller.UpdateCustomerFirstName(1, "New");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(updated);
        }

        [Fact]
        public async Task UpdateCustomerFirstName_ShouldReturnNotFound_WhenNull()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.UpdateCustomerFirstName(1, "New"))
                 .ReturnsAsync((CustomerDTO)null!);

            var result = await controller.UpdateCustomerFirstName(1, "New");

            result.Should().BeOfType<NotFoundResult>();
        }
        #endregion

        #region PUT: update/ln/{id}
        [Fact]
        public async Task UpdateCustomerLastName_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var updated = SampleDto();
            _repo.Setup(r => r.UpdateCustomerLastName(1, "New"))
                 .ReturnsAsync(updated);

            var result = await controller.UpdateCustomerLastName(1, "New");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(updated);
        }

        [Fact]
        public async Task UpdateCustomerLastName_ShouldReturnNotFound_WhenNull()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.UpdateCustomerLastName(1, "New"))
                 .ReturnsAsync((CustomerDTO)null!);

            var result = await controller.UpdateCustomerLastName(1, "New");

            result.Should().BeOfType<NotFoundResult>();
        }
        #endregion

        #region PUT: update/email/{id}
        [Fact]
        public async Task UpdateCustomerEmail_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var updated = SampleDto();
            _repo.Setup(r => r.UpdateCustomerEmail(1, "new@x.com"))
                 .ReturnsAsync(updated);

            var result = await controller.UpdateCustomerEmail(1, "new@x.com");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(updated);
        }

        [Fact]
        public async Task UpdateCustomerEmail_ShouldReturnNotFound_WhenNull()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.UpdateCustomerEmail(1, "new@x.com"))
                 .ReturnsAsync((CustomerDTO)null!);

            var result = await controller.UpdateCustomerEmail(1, "new@x.com");

            result.Should().BeOfType<NotFoundResult>();
        }
        #endregion

        #region PUT: update/store/{id}
        [Fact]
        public async Task AssignStoreToCustomer_ShouldReturnBadRequest_WhenValidatorFails()
        {
            // Real validator: StoreId must be > 0
            var validator = MakeStoreIdOnlyValidator();
            var controller = CreateController(validator);

            // Pass invalid StoreId (0) → validation fails
            var result = await controller.AssignStoreToCustomer(1, 0);

            var bad = result as BadRequestObjectResult;
            bad.Should().NotBeNull();

            var errors = bad!.Value as IEnumerable<ValidationFailure>;
            errors.Should().NotBeNull();
            errors!.Should().ContainSingle(e => e.PropertyName == nameof(CustomerDTO.StoreId));
        }

        [Fact]
        public async Task AssignStoreToCustomer_ShouldReturnOk_WhenUpdated()
        {
            // Real validator: StoreId must be > 0
            var validator = MakeStoreIdOnlyValidator();
            var controller = CreateController(validator);

            var updated = SampleDto();
            _repo.Setup(r => r.AssignStoreToCustomer(1, 5))
                 .ReturnsAsync(updated);

            var result = await controller.AssignStoreToCustomer(1, 5);

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(updated);
        }
        #endregion

        #region PUT: update/phone/{id}
        [Fact]
        public async Task UpdateCustomerPhone_ShouldReturnOk_WhenFound()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            var updated = SampleDto();
            _repo.Setup(r => r.UpdateCustomerPhone(1, "8888888888"))
                 .ReturnsAsync(updated);

            var result = await controller.UpdateCustomerPhone(1, "8888888888");

            var ok = result as OkObjectResult;
            ok.Should().NotBeNull();
            ok!.Value.Should().Be(updated);
        }

        [Fact]
        public async Task UpdateCustomerPhone_ShouldReturnNotFound_WhenNull()
        {
            var validator = MakeBasicAddValidator(requireFirstName: false);
            var controller = CreateController(validator);

            _repo.Setup(r => r.UpdateCustomerPhone(1, "8888888888"))
                 .ReturnsAsync((CustomerDTO)null!);

            var result = await controller.UpdateCustomerPhone(1, "8888888888");

            result.Should().BeOfType<NotFoundResult>();
        }
        #endregion
    }
}