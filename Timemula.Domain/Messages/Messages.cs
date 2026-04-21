namespace Timemula.Domain.Messages;

public struct Messages
{
    public const string Successful = "Successful";
    public const string ErrorMessage = "Beklenmeyen bir hata oluştu.";
    public const string NoUser = "Böyle bir kullanıcı yok";
    public const string RefreshTokenExpired = "Refreshtoken suresi dolmus";
    public const string ForeignKeyError = "Bu kayıt başka bir tabloda kullanıldığı için silinemez, bu kayda bağlı alt kayıtlar var.";
    public const string RegisterInformationExist = "Kayıt sırasında kullanmış olduğunuz bilgilerden bir kısmı ya da hepsi zaten kayıtlı";
    public const string DataNotFound = "Aradığınız kayıt bulunamadı";
}