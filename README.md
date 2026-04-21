# Timemula Core API

Timemula Core API, kurs, stüdyo ve çok branşlı eğitim/hizmet işletmelerinin operasyonlarını yönetmek için geliştirilmiş bir `ASP.NET Core Web API` projesidir.

Bu backend; kullanıcı yönetimi, müşteri kaydı, ders planlama, eğitmen takibi, paket ve hizmet yönetimi, ödeme/tahsilat süreçleri ve temel muhasebe akışlarını tek bir API altında toplar.

## Projenin Amacı

Bu proje aşağıdaki iş ihtiyaçlarını karşılamayı hedefler:

- müşteri ve öğrenci kayıt süreçlerini yönetmek
- ders, hizmet ve paket yapılarını tanımlamak
- müşterilere paket ve ders atamak
- eğitmen, sınıf ve zaman planlamasını takip etmek
- ödeme, taksit, tahsilat ve borç süreçlerini yürütmek
- kurum içi operasyonu raporlanabilir hale getirmek

## Başlıca Yetenekler

### 1. Kurum Kurulum ve Setup Süreci

- şirket başlangıç adımlarını takip etme
- kurulum step durumlarını güncelleme ve kontrol etme

İlgili API yüzeyi:

- `CompanyController`

### 2. Müşteri Yönetimi

- müşteri oluşturma, güncelleme, silme ve detay görüntüleme
- müşteri filtreleme
- haftalık doğum günü takibi
- sağlık bilgileri yönetimi
- veli tipi, kan grubu ve benzeri referans verileri ile çalışma

İlgili API yüzeyi:

- `CustomerController`
- `CustomerHealthController`
- `ParentTypeController`
- `BloodGroupController`
- `DiseaseMainController`

### 3. Ders, Hizmet ve Paket Yönetimi

- kategori ve alt kategori yönetimi
- ders tanımlama
- ders görseli yükleme
- ana hizmet ve alt hizmet yönetimi
- paket oluşturma ve ders bazlı paket listeleme
- paket gelirlerini izleme

İlgili API yüzeyi:

- `CategoryController`
- `SubCategoryController`
- `LessonController`
- `ArtServiceController`
- `SubServiceController`
- `ArtPackageController`

### 4. Ders Planlama ve Operasyon

- müşteriye ders atama
- geçici ders planı oluşturma
- planı aktif ders akışına çevirme
- ders değişikliği ve onay süreçleri
- haftalık ders özetleri
- aktif dersler ve yaklaşan bitişler
- günlük öğrenci yoğunluğu takibi

İlgili API yüzeyi:

- `CustomerLessonController`
- `CustomerLessonTempController`
- `ActualCustomerLessonController`
- `LessonEducatorController`

### 5. Eğitmen ve Personel Yönetimi

- personel kayıtları
- eğitmen listesi
- eğitmen çalışma gün ve saatleri
- eğitmen ders maliyetleri
- tamamlanan dersler ve eğitmen bazlı kazanım takibi

İlgili API yüzeyi:

- `StaffController`
- `StaffTypeController`
- `EducatorDaysHoursController`
- `EducatorLessonCostController`
- `SalaryTypeController`

### 6. Sınıf ve Kaynak Yönetimi

- sınıf tanımlama
- paket-sınıf eşleştirme
- alt hizmet-sınıf eşleştirme

İlgili API yüzeyi:

- `ClassroomController`
- `PackageClassroomController`
- `SubServiceClassroomController`

### 7. Finans, Tahsilat ve Muhasebe

- ödeme alma ve ödeme tipi yönetimi
- taksit planı oluşturma
- müşteri taksitlerini takip etme
- tahsilat kayıtları
- kasa ve kasa hareketleri
- muhasebe hareketleri
- satış, borç ve bakiye raporları

İlgili API yüzeyi:

- `PaymentController`
- `PaymentTypeController`
- `InstallmentMainController`
- `InstallmentSubController`
- `CustomerInstallmentController`
- `DeptCollectionController`
- `CashBoxController`
- `CashBoxTransactionController`
- `AccountingTransactionController`

### 8. Randevu, Ürün ve Tedarikçi Yönetimi

- randebu talepleri oluşturma ve tamamlama
- ürün kayıtları
- tedarikçi yönetimi

İlgili API yüzeyi:

- `MeetingRequestController`
- `ProductController`
- `SupplierController`

### 9. Yardımcı Tanım ve Referans Veriler

- şehir ve ilçe verileri
- katılımcı tipi
- personel tipi
- hastalık ana/alt kırılımı
- arama kaynakları

İlgili API yüzeyi:

- `CityController`
- `ParticipantController`
- `ParticipantTypeController`
- `SearchResourceController`

## Teknik Mimari

Proje katmanlı mimariyle organize edilmiştir:

- `Timemula.WebApi`: dış dünyaya açılan API katmanı
- `Timemula.Service`: iş servisleri
- `Timemula.Persistence`: veritabanı erişimi ve repository
- `Timemula.Domain`: entity, enum, abstract yapılar ve domain modelleri
- `Timemula.Infrastructure`: altyapı ve ortak teknik bileşenler
- `Timemula.Application`: uygulama sözleşmeleri, DTO ve servis arayüzleri

## Kullanılan Teknolojiler

- `.NET 9`
- `ASP.NET Core Web API`
- `Entity Framework Core`
- `PostgreSQL`
- `JWT Bearer Authentication`
- `FluentValidation`
- `Serilog`
- `Swagger`
- `Docker Compose`

## Geliştirme Ortamında Çalıştırma

### Gereksinimler

- `.NET SDK 9`
- `Docker` ve `Docker Compose`
- isteğe bağlı olarak `PostgreSQL`

### 1. Ortam Değişkenlerini Hazırlama

Proje kökünde `.env` dosyası kullanılmaktadır. Veritabanı ve token ayarlarının tanımlı olması gerekir.

### 2. Docker ile Çalıştırma

```bash
docker compose up --build
```

Bu yapı şu servisleri ayağa kaldırır:

- `postgres`
- `timemula.webapi`

API varsayılan olarak şu porttan yayınlanır:

- `http://localhost:5000`

### 3. Uygulamayı Lokal Çalıştırma

```bash
dotnet restore
dotnet build
dotnet run --project .\Timemula.WebApi\Timemula.WebApi.csproj
```

## Swagger

Geliştirme ortamında Swagger arayüzü aktiftir.

Örnek adres:

- `https://localhost:<port>/swagger`

## Veritabanı

Uygulama açılırken migration işlemi otomatik uygulanacak şekilde yapılandırılmıştır.

Bağlantı dizesi `appsettings.json` veya environment variable üzerinden beslenir.

Docker senaryosunda PostgreSQL bağlantısı `docker-compose.yml` içinden yapılandırılmıştır.

## Güvenlik Notları

Projeyi canlı ortama taşımadan önce aşağıdaki başlıklar gözden geçirilmelidir:

- gizli bilgilerin `appsettings.json` içinde tutulmaması
- dosya yükleme doğrulamalarının gözden geçirilmesi
- kritik finansal akışlar için test kapsamının artırılması

## Geliştirme Öncelikleri

Bu proje üzerinde geliştirme yapılacaksa önerilen öncelik sırası:

1. test altyapısının güçlendirilmesi
2. raporlama ve dashboard kabiliyetlerinin artırılması

## Kısa Özet

Timemula, eğitim ve hizmet odaklı işletmeler için geliştirilmiş kapsamlı bir operasyon backend'idir. Sistem; müşteri, ders, eğitmen, paket, ödeme, tahsilat ve muhasebe süreçlerini merkezi biçimde yönetmeye odaklanır.
