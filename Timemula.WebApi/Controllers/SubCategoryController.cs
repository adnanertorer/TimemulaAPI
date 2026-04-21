using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.SubCategoryServices;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers
{
    [Authorize]
    public class SubCategoryController(ISubCategoryService service, IValidator<SubCategoryModel> validator) : ApiControllerBase
    {
        private readonly ISubCategoryService _service = service;
        public readonly IValidator<SubCategoryModel> _validator = validator;

        [HttpPost]
        public async Task<IActionResult> Add(SubCategoryModel resource, CancellationToken cancellationToken)
        {
            ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

            if (!validationResult.IsValid)
            {
                validationResult.AddToModelState(this.ModelState);

                return BadRequest(validationResult);
            }

            var isExistsResponse = await _service.IsExists(resource.Name, resource.CategoryId, cancellationToken);

            if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
            {
                return BadRequest(new ValidationResult
                {
                    Errors = new System.Collections.Generic.List<ValidationFailure>
                    {
                      BussinesErrors.SubCategoryIsAlreadyExists
                    }
                });
            }

            var response = await _service.Add(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update(SubCategoryModel resource, CancellationToken cancellationToken)
        {
            ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

            if (!validationResult.IsValid)
            {
                validationResult.AddToModelState(this.ModelState);

                return BadRequest(validationResult);
            }

            var isExistsResponse = await _service.IsExists(resource.Id, cancellationToken);

            if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
            {
                return BadRequest(new ValidationResult
                {
                    Errors = new System.Collections.Generic.List<ValidationFailure>
                    {
                      BussinesErrors.SubCategoryNotFound
                    }
                });
            }

            var response = await _service.Update(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(long id, CancellationToken cancellationToken)
        {
            var isExistsResponse = await _service.IsExists(id, cancellationToken);

            if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
            {
                return BadRequest(new ValidationResult
                {
                    Errors = new System.Collections.Generic.List<ValidationFailure>
                    {
                      BussinesErrors.SubCategoryNotFound
                    }
                });
            }

            var response = await _service.GetDetail(id, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
        {
            var isExistsResponse = await _service.IsExists(id, cancellationToken);

            if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
            {
                return BadRequest(new ValidationResult
                {
                    Errors = new System.Collections.Generic.List<ValidationFailure>
                    {
                      BussinesErrors.SubCategoryNotFound
                    }
                });
            }

            var response = await _service.Remove(id, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> List(PageRequestWithCategoryIdRequest pageRequest, CancellationToken cancellationToken)
        {
            var response = await _service.List(pageRequest, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        public async Task<IActionResult> ListAll(CancellationToken cancellationToken)
        {
            var response = await _service.ListAll(cancellationToken);
            return FromClientMessageResponse(response);
        }
    }
}
