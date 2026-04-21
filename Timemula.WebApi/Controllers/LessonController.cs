using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.LessonServices;
using Timemula.Domain.Entities;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class LessonController(ILessonService service, IWebHostEnvironment webHostEnvironment, IValidator<Lesson> validator) : ApiControllerBase
{
    private readonly ILessonService _service = service;
    private readonly IWebHostEnvironment _webHostEnvironment = webHostEnvironment;
    private readonly IValidator<Lesson> _validator = validator;

    [HttpPost, DisableRequestSizeLimit]
    public async Task<IActionResult> Add(CancellationToken cancellationToken)
    {
        if(Request.Form == null)
        {
            return BadRequest("Invalid form data.");
        }

        if(Request.Form.Files == null || Request.Form.Files.Count == 0)
        {
            return BadRequest("No files uploaded.");
        }

        if(Request.Form.Files.Count > 1)
        {
            return BadRequest("Multiple files uploaded. Only one file is allowed.");
        }

        if(Request.Form["categoryId"].Count == 0 ||
           Request.Form["lessonName"].Count == 0 ||
           Request.Form["subCategoryId"].Count == 0 ||
           Request.Form["lessonPhoto"].Count == 0)
        {
            return BadRequest("Missing required form fields.");
        }

        var lessonResource = new Lesson
        {
            CategoryId = long.Parse(Request.Form["categoryId"]!),
            LessonName = Request.Form["lessonName"]!,
            SubCategoryId = long.Parse(Request.Form["subCategoryId"]!)
        };

        ValidationResult validationResult = await _validator.ValidateAsync(lessonResource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(lessonResource.LessonName, lessonResource.CategoryId, lessonResource.SubCategoryId, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.LessonAlreadyExists
                }
            });
        }

        if (Request.Form.Files.Count > 0)
        {
            var file = Request.Form.Files[0];
            string imageFileName = Request.Form["lessonPhoto"]!;

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "lesson-images");
            lessonResource.LessonPhoto = Guid.NewGuid().ToString() + "_" + imageFileName;
            var filePath = Path.Combine(uploadsFolder, lessonResource.LessonPhoto);

            if (file.Length > 0)
            {
                using var fileStream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(fileStream);
            }
        }

        var response = await _service.Add(lessonResource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CancellationToken cancellationToken)
    {
         if(Request.Form["categoryId"].Count == 0 ||
           Request.Form["lessonName"].Count == 0 ||
           Request.Form["subCategoryId"].Count == 0 ||
           Request.Form["id"].Count == 0)
        {
            return BadRequest("Missing required form fields.");
        }
        
        var lessonResource = new Lesson
        {
            CategoryId = int.Parse(Request.Form["categoryId"]!),
            LessonName = Request.Form["lessonName"]!,
            SubCategoryId = int.Parse(Request.Form["subCategoryId"]!),
            Id = long.Parse(Request.Form["id"]!)
        };

        ValidationResult validationResult = await _validator.ValidateAsync(lessonResource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(lessonResource.Id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.LessonNotFound
                }
            });
        }

        if (Request.Form.Files.Count > 0)
        {
            if(Request.Form["id"].Count == 0)
            {
                return BadRequest("Missing id.");
            }
            var id = long.Parse(Request.Form["id"]!);
            var modelResponse = await _service.GetDetail(id, cancellationToken);
            if (modelResponse.Success)
            {
                lessonResource.CreatedAt = modelResponse.DynamicClass!.CreatedAt;
                lessonResource.CreatedBy = modelResponse.DynamicClass!.CreatedBy;
            }

            var file = Request.Form.Files[0];
            var imageFileName = Request.Form["lessonPhoto"];

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "lesson-images");
            lessonResource.LessonPhoto = Guid.NewGuid().ToString() + "_" + imageFileName;
            var filePath = Path.Combine(uploadsFolder, lessonResource.LessonPhoto);

            if (file.Length > 0)
            {
                using var fileStream = new FileStream(filePath, FileMode.Create);
                file.CopyTo(fileStream);
            }
        }
        else
        {
            var modelResponse = await _service.GetDetail(lessonResource.Id, cancellationToken);
            if (modelResponse.Success)
            {
                lessonResource.LessonPhoto = modelResponse.DynamicClass!.LessonPhoto;
                lessonResource.CreatedAt = modelResponse.DynamicClass!.CreatedAt;
                lessonResource.CreatedBy = modelResponse.DynamicClass!.CreatedBy;
            }
        }

        var response = await _service.Update(lessonResource, cancellationToken);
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
                  BussinesErrors.LessonNotFound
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
                  BussinesErrors.LessonNotFound
                }
            });
        }

        var response = await _service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.List(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByCategory(PageRequestCategoryWithSubCategoryRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.ListByCategory(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
