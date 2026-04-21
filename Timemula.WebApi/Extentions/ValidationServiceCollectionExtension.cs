using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Timemula.Application.Dtos;
using Timemula.Application.Validations;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.Entities;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.WebApi.Extentions;

public static class ValidationServiceCollectionExtension
{
    public static IServiceCollection AddValidationServiceCollection(this IServiceCollection services)
    {
        services.AddScoped<IValidator<RegisterCompanyModel>, RegisterCompanyModelValidator>();
        services.AddScoped<IValidator<LoginResource>, LoginResourceValidation>();
        services.AddScoped<IValidator<ForgotPasswordModel>, ForgotPasswordModelValidator>();
        services.AddScoped<IValidator<ResetPasswordModel>, ResetPasswordModelValidator>();
        services.AddScoped<IValidator<ClassroomForLessonModel>, ClassroomForLessonModelValidation>();
        services.AddScoped<IValidator<StaffModel>, StaffValidation>();
        services.AddScoped<IValidator<LessonPackageModel>, LessonPackageModelValidation>();
        services.AddScoped<IValidator<CustomerModel>, CustomerModelValidation>();
        services.AddScoped<IValidator<EducatorCostModel>, EducatorCostModelValidation>();
        services.AddScoped<IValidator<Category>, CategoryValidation>();
        services.AddScoped<IValidator<CategoryModel>, CategoryModelValidation>();
        services.AddScoped<IValidator<SubCategoryModel>, SubCategoryValidation>();
        services.AddScoped<IValidator<LessonEducatorModel>, LessonEducatorValidation>();
        services.AddScoped<IValidator<PackageClassroomModel>, PackageClassroomValidation>();
        services.AddScoped<IValidator<SellPackageCriteria>, SellPackageCriteriaValidation>();
        services.AddScoped<IValidator<ClassroomModel>, ClassroomValidation>();
        services.AddScoped<IValidator<Lesson>, LessonValidation>();
        services.AddScoped<IValidator<EducatorDaysHourModel>, EducatorDayHourValidation>();
        services.AddScoped<IValidator<PaymentModel>, PaymentValidation>();
        services.AddScoped<IValidator<CashBoxModel>, CashBoxValidation>();
        services.AddScoped<IValidator<MeetingRequestModel>, MeetingRequestValidation>();
        services.AddScoped<IValidator<ArtPackageResource>, ArtPackageResourceValidation>();
        services.AddScoped<IValidator<SearchResourceModel>, SearchResourceModelValidation>();
        services.AddScoped<IValidator<ParentTypeModel>, ParentTypeValidation>();
        services.AddScoped<IValidator<DiseaseMainModel>, DiseaseMainModelValidator>();
        services.AddScoped<IValidator<DiseaseSubModel>, DiseaseSubModelValidation>();
        services.AddScoped<IValidator<CustomerLessonsTempModel>, CustomerLessonsTempModelValidator>();
        services.AddScoped<IValidator<DeptCollectionModel>, DeptCollectionModelValidation>();
        services.AddScoped<IValidator<SupplierModel>, SupplierModelValidation>();
        services.AddScoped<IValidator<ProductModel>, ProductModelValidator>();
        services.AddScoped<IValidator<WarehouseModel>, WarehouseModelValidator>();
        return services;
    }
}
