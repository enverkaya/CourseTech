using CourseTech.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CourseTech.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // Veritabanı bağlantısını DbContext sınıfına aktarır
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Anasayfa slider kayıtları
        public DbSet<HomeSlider> HomeSliders { get; set; }

        // Hakkımızda bilgileri
        public DbSet<About> Abouts { get; set; }

        // Hakkımızda kartları
        public DbSet<AboutCard> AboutCards { get; set; }

        // Özellikler bölümü
        public DbSet<FeatureSection> FeatureSections { get; set; }

        // Özellik kartları
        public DbSet<FeatureCard> FeatureCards { get; set; }

        // Eğitim programları
        public DbSet<EducationProgram> EducationPrograms { get; set; }

        // Hizmetler bölümü
        public DbSet<ServiceSection> ServiceSections { get; set; }

        // Hizmet kartları
        public DbSet<ServiceCard> ServiceCards { get; set; }

        // Çağrı ve yönlendirme bölümü
        public DbSet<CallToAction> CallToActions { get; set; }

        // Eğitim modelleri
        public DbSet<EducationModel> EducationModels { get; set; }

        // Sıkça sorulan sorular
        public DbSet<FrequentlyAskedQuestion> FrequentlyAskedQuestions { get; set; }

        // Sıkça sorulan sorular bölümü
        public DbSet<FaqSection> FaqSections { get; set; }

        // Öğretmen bilgileri
        public DbSet<Teacher> Teachers { get; set; }

        // Site genel ayarları
        public DbSet<SiteSetting> SiteSettings { get; set; }

        // İletişim formundan gelen mesajlar
        public DbSet<ContactMessage> ContactMessages { get; set; }

        // Öğrenci kayıtları
        public DbSet<Student> Students { get; set; }

        // Sınıf kayıtları
        public DbSet<Classroom> Classrooms { get; set; }

        // Öğrencilerin ödeme planları
        public DbSet<StudentPaymentPlan> StudentPaymentPlans { get; set; }

        // Öğrencilerin taksitleri
        public DbSet<Installment> Installments { get; set; }

        // Öğrencilerden alınan tahsilatlar
        public DbSet<Payment> Payments { get; set; }

        // Eğitim dönemi kayıtları
        public DbSet<AcademicPeriod> AcademicPeriods { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tablolarının yapılandırmasını uygular
            base.OnModelCreating(modelBuilder);

            // ==================== EĞİTİM DÖNEMİ İLİŞKİLERİ ====================

            // Sınıf ve eğitim dönemi ilişkisi
            modelBuilder.Entity<Classroom>()
                .HasOne(c => c.AcademicPeriod)
                .WithMany()
                .HasForeignKey(c => c.AcademicPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            // Öğrenci ve eğitim dönemi ilişkisi
            modelBuilder.Entity<Student>()
                .HasOne(s => s.AcademicPeriod)
                .WithMany()
                .HasForeignKey(s => s.AcademicPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ödeme planı ve eğitim dönemi ilişkisi
            modelBuilder.Entity<StudentPaymentPlan>()
                .HasOne(p => p.AcademicPeriod)
                .WithMany()
                .HasForeignKey(p => p.AcademicPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            // Taksit ve eğitim dönemi ilişkisi
            modelBuilder.Entity<Installment>()
                .HasOne(i => i.AcademicPeriod)
                .WithMany()
                .HasForeignKey(i => i.AcademicPeriodId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tahsilat ve eğitim dönemi ilişkisi
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.AcademicPeriod)
                .WithMany()
                .HasForeignKey(p => p.AcademicPeriodId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==================== ÖĞRENCİ VE SINIF İLİŞKİLERİ ====================

            // Sınıf silindiğinde öğrencinin sınıf bağlantısı kaldırılır
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Classroom)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassroomId)
                .OnDelete(DeleteBehavior.SetNull);

            // Öğretmen ve sınıf arasındaki çoktan çoğa ilişki
            modelBuilder.Entity<Teacher>()
                .HasMany(t => t.Classrooms)
                .WithMany(c => c.Teachers);

            // Öğretmen silindiğinde sınıfın sorumlu öğretmen bağlantısı kaldırılır
            modelBuilder.Entity<Classroom>()
                .HasOne(c => c.ClassTeacher)
                .WithMany()
                .HasForeignKey(c => c.ClassTeacherId)
                .OnDelete(DeleteBehavior.SetNull);


            // ==================== FİNANSAL İLİŞKİLER ====================

            // Öğrenci silindiğinde ödeme planı korunur.
            // Yalnızca öğrenci bağlantısı kaldırılır.
            modelBuilder.Entity<StudentPaymentPlan>()
                .HasOne(p => p.Student)
                .WithMany()
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.SetNull);

            // Ödeme planı ve taksit ilişkisi
            modelBuilder.Entity<Installment>()
                .HasOne(i => i.StudentPaymentPlan)
                .WithMany(p => p.Installments)
                .HasForeignKey(i => i.StudentPaymentPlanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tahsilatın bir ödeme planına bağlı olması zorunludur.
            // Tahsilatı bulunan ödeme planının silinmesini engeller.
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.StudentPaymentPlan)
                .WithMany(s => s.Payments)
                .HasForeignKey(p => p.StudentPaymentPlanId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            // Taksit ve tahsilat ilişkisi
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Installment)
                .WithMany(i => i.Payments)
                .HasForeignKey(p => p.InstallmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ödeme planındaki toplam tutarın hassasiyeti
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            // Taksit tutarının hassasiyeti
            modelBuilder.Entity<Installment>()
                .Property(i => i.Amount)
                .HasPrecision(18, 2);

            // Tahsilat tutarının hassasiyeti
            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            // Aynı tahsilat işleminin ikinci kez kaydedilmesini engeller
            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.OperationId)
                .IsUnique()
                .HasFilter("[OperationId] IS NOT NULL");

            // Öğrenci ödeme planı sorgularını hızlandırır
            modelBuilder.Entity<StudentPaymentPlan>()
                .HasIndex(p => p.StudentId);

            // Taksitlerin ödeme planı içindeki sıra numarası benzersizdir
            modelBuilder.Entity<Installment>()
                .HasIndex(i => new
                {
                    i.StudentPaymentPlanId,
                    i.InstallmentNumber
                })
                .IsUnique();

            // Tahsilat iptalinde kullanılan Identity kullanıcı kimliği
            modelBuilder.Entity<Payment>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(p => p.CancelledByUserId)
                .OnDelete(DeleteBehavior.Restrict);


            // ==================== EĞİTİM DÖNEMİ ====================

            // Eğitim döneminin adının maksimum karakter uzunluğu
            modelBuilder.Entity<AcademicPeriod>()
                .Property(p => p.Name)
                .HasMaxLength(50)
                .IsRequired();

            // Aynı isimde ikinci eğitim döneminin oluşturulmasını engeller
            modelBuilder.Entity<AcademicPeriod>()
                .HasIndex(p => p.Name)
                .IsUnique();

            // Aynı anda en fazla bir eğitim döneminin aktif olmasını sağlar
            modelBuilder.Entity<AcademicPeriod>()
                .HasIndex(p => p.IsActive)
                .IsUnique()
                .HasFilter("[IsActive] = 1");

            // Eğitim döneminin bitiş tarihi başlangıç tarihinden önce olamaz
            modelBuilder.Entity<AcademicPeriod>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_AcademicPeriod_DateRange",
                    "[EndDate] >= [StartDate]"));


            // ==================== ÖĞRENCİ ====================

            // Öğrencinin adının maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.FirstName)
                .HasMaxLength(100);

            // Öğrencinin soyadının maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.LastName)
                .HasMaxLength(100);

            // Öğrencinin telefon numarasının maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.PhoneNumber)
                .HasMaxLength(20);

            // Velinin ad ve soyadının maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.ParentFullName)
                .HasMaxLength(150);

            // Velinin telefon numarasının maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.ParentPhoneNumber)
                .HasMaxLength(20);

            // Velinin öğrenciye yakınlık bilgisinin maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.ParentRelationship)
                .HasMaxLength(50);

            // Öğrencinin eğitim türünün maksimum karakter uzunluğu
            modelBuilder.Entity<Student>()
                .Property(s => s.EducationType)
                .HasMaxLength(20);


            // ==================== SINIF ====================

            // Sınıf adının maksimum karakter uzunluğu
            modelBuilder.Entity<Classroom>()
                .Property(c => c.Name)
                .HasMaxLength(100);

            // Sınıf açıklamasının maksimum karakter uzunluğu
            modelBuilder.Entity<Classroom>()
                .Property(c => c.Description)
                .HasMaxLength(500);


            // ==================== ÖĞRETMEN ====================

            // Öğretmenin ad ve soyadının maksimum karakter uzunluğu
            modelBuilder.Entity<Teacher>()
                .Property(t => t.FullName)
                .HasMaxLength(150);

            // Öğretmenin branşının maksimum karakter uzunluğu
            modelBuilder.Entity<Teacher>()
                .Property(t => t.Branch)
                .HasMaxLength(100);

            // Öğretmen açıklamasının maksimum karakter uzunluğu
            modelBuilder.Entity<Teacher>()
                .Property(t => t.Description)
                .HasMaxLength(1000);

            // Öğretmen fotoğraf yolunun maksimum karakter uzunluğu
            modelBuilder.Entity<Teacher>()
                .Property(t => t.ImageUrl)
                .HasMaxLength(500);

            // Öğretmenin telefon numarasının maksimum karakter uzunluğu
            modelBuilder.Entity<Teacher>()
                .Property(t => t.PhoneNumber)
                .HasMaxLength(20);

            // Öğretmenin e-posta adresinin maksimum karakter uzunluğu
            modelBuilder.Entity<Teacher>()
                .Property(t => t.Email)
                .HasMaxLength(256);


            // ==================== ÖDEME PLANI ====================

            // Ödeme planı açıklamasının maksimum karakter uzunluğu
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.Description)
                .HasMaxLength(500);

            // Öğrencinin silinmeden önceki kimlik numarasına göre sorguları hızlandırır
            modelBuilder.Entity<StudentPaymentPlan>()
                .HasIndex(p => p.OriginalStudentId);

            // Ödeme planında saklanan öğrenci adı
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.StudentFirstName)
                .HasMaxLength(100)
                .IsRequired();

            // Ödeme planında saklanan öğrenci soyadı
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.StudentLastName)
                .HasMaxLength(100)
                .IsRequired();

            // Ödeme planında saklanan öğrenci telefon numarası
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.StudentPhoneNumber)
                .HasMaxLength(20);

            // Ödeme planında saklanan öğrencinin eğitim türü
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.StudentEducationType)
                .HasMaxLength(20)
                .IsRequired();

            // Ödeme planında saklanan öğrencinin sınıf adı
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.StudentClassroomName)
                .HasMaxLength(100);

            // Ödeme planında saklanan velinin adı ve soyadı
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.ParentFullName)
                .HasMaxLength(150)
                .IsRequired();

            // Ödeme planında saklanan velinin telefon numarası
            modelBuilder.Entity<StudentPaymentPlan>()
                .Property(p => p.ParentPhoneNumber)
                .HasMaxLength(20)
                .IsRequired();

            // ==================== TAKSİT ====================

            // Taksit açıklamasının maksimum karakter uzunluğu
            modelBuilder.Entity<Installment>()
                .Property(i => i.Description)
                .HasMaxLength(500);


            // ==================== TAHSİLAT ====================

            // Ödeme yönteminin maksimum karakter uzunluğu
            modelBuilder.Entity<Payment>()
                .Property(p => p.PaymentMethod)
                .HasMaxLength(50);

            // Tahsilat açıklamasının maksimum karakter uzunluğu
            modelBuilder.Entity<Payment>()
                .Property(p => p.Description)
                .HasMaxLength(500);

            // Tahsilat iptal nedeninin maksimum karakter uzunluğu
            modelBuilder.Entity<Payment>()
                .Property(p => p.CancellationReason)
                .HasMaxLength(500);

            // Tahsilat sırasında kaydedilen öğrenci adı
            modelBuilder.Entity<Payment>()
                .Property(p => p.StudentFirstName)
                .HasMaxLength(100)
                .IsRequired();

            // Tahsilat sırasında kaydedilen öğrenci soyadı
            modelBuilder.Entity<Payment>()
                .Property(p => p.StudentLastName)
                .HasMaxLength(100)
                .IsRequired();

            // Tahsilat sırasında kaydedilen öğrencinin eğitim türü
            modelBuilder.Entity<Payment>()
                .Property(p => p.StudentEducationType)
                .HasMaxLength(20)
                .IsRequired();

            // Tahsilat sırasında kaydedilen öğrencinin sınıf adı
            modelBuilder.Entity<Payment>()
                .Property(p => p.StudentClassroomName)
                .HasMaxLength(100);


            // ==================== HOME SLIDER ====================

            // Slider ana başlığı
            modelBuilder.Entity<HomeSlider>().Property(x => x.Title).HasMaxLength(150);

            // Slider alt başlığı
            modelBuilder.Entity<HomeSlider>().Property(x => x.Subtitle).HasMaxLength(200);

            // Slider açıklaması
            modelBuilder.Entity<HomeSlider>().Property(x => x.Description).HasMaxLength(1000);

            // Slider görsel yolu
            modelBuilder.Entity<HomeSlider>().Property(x => x.ImageUrl).HasMaxLength(500);

            // Birinci buton metni
            modelBuilder.Entity<HomeSlider>().Property(x => x.ButtonText).HasMaxLength(100);

            // Birinci buton bağlantısı
            modelBuilder.Entity<HomeSlider>().Property(x => x.ButtonUrl).HasMaxLength(500);

            // İkinci buton metni
            modelBuilder.Entity<HomeSlider>().Property(x => x.SecondButtonText).HasMaxLength(100);

            // İkinci buton bağlantısı
            modelBuilder.Entity<HomeSlider>().Property(x => x.SecondButtonUrl).HasMaxLength(500);

            // Birinci kart başlığı
            modelBuilder.Entity<HomeSlider>().Property(x => x.FirstCardTitle).HasMaxLength(150);

            // Birinci kart açıklaması
            modelBuilder.Entity<HomeSlider>().Property(x => x.FirstCardDescription).HasMaxLength(500);

            // Birinci kart ikonu
            modelBuilder.Entity<HomeSlider>().Property(x => x.FirstCardIcon).HasMaxLength(100);

            // İkinci kart başlığı
            modelBuilder.Entity<HomeSlider>().Property(x => x.SecondCardTitle).HasMaxLength(150);

            // İkinci kart açıklaması
            modelBuilder.Entity<HomeSlider>().Property(x => x.SecondCardDescription).HasMaxLength(500);

            // İkinci kart ikonu
            modelBuilder.Entity<HomeSlider>().Property(x => x.SecondCardIcon).HasMaxLength(100);


            // ==================== ABOUT ====================

            // Hakkımızda ana başlığı
            modelBuilder.Entity<About>().Property(x => x.Title).HasMaxLength(150);

            // Hakkımızda alt başlığı
            modelBuilder.Entity<About>().Property(x => x.Subtitle).HasMaxLength(200);

            // Hakkımızda açıklaması
            modelBuilder.Entity<About>().Property(x => x.Description).HasMaxLength(2000);

            // Hakkımızda görsel yolu
            modelBuilder.Entity<About>().Property(x => x.ImageUrl).HasMaxLength(500);


            // ==================== ABOUT CARD ====================

            // Kart başlığı
            modelBuilder.Entity<AboutCard>().Property(x => x.Title).HasMaxLength(150);

            // Kart açıklaması
            modelBuilder.Entity<AboutCard>().Property(x => x.Description).HasMaxLength(500);

            // Kart ikonu
            modelBuilder.Entity<AboutCard>().Property(x => x.Icon).HasMaxLength(100);


            // ==================== FEATURE SECTION ====================

            // Bölüm üst başlığı
            modelBuilder.Entity<FeatureSection>().Property(x => x.SectionTitle).HasMaxLength(150);

            // Bölüm üst açıklaması
            modelBuilder.Entity<FeatureSection>().Property(x => x.SectionDescription).HasMaxLength(500);

            // Bölüm ana başlığı
            modelBuilder.Entity<FeatureSection>().Property(x => x.Title).HasMaxLength(200);

            // Bölüm açıklaması
            modelBuilder.Entity<FeatureSection>().Property(x => x.Description).HasMaxLength(1500);

            // Bölüm görsel yolu
            modelBuilder.Entity<FeatureSection>().Property(x => x.ImageUrl).HasMaxLength(500);


            // ==================== FEATURE CARD ====================

            // Özellik kartı başlığı
            modelBuilder.Entity<FeatureCard>().Property(x => x.Title).HasMaxLength(150);

            // Özellik kartı açıklaması
            modelBuilder.Entity<FeatureCard>().Property(x => x.Description).HasMaxLength(500);

            // Özellik kartı ikonu
            modelBuilder.Entity<FeatureCard>().Property(x => x.Icon).HasMaxLength(100);

            // Birinci küçük etiket
            modelBuilder.Entity<FeatureCard>().Property(x => x.FirstTag).HasMaxLength(100);

            // İkinci küçük etiket
            modelBuilder.Entity<FeatureCard>().Property(x => x.SecondTag).HasMaxLength(100);


            // ==================== EDUCATION PROGRAM ====================

            // Eğitim programı adı
            modelBuilder.Entity<EducationProgram>().Property(x => x.Name).HasMaxLength(100);

            // Eğitim programı ikonu
            modelBuilder.Entity<EducationProgram>().Property(x => x.Icon).HasMaxLength(100);

            // Eğitim programı kısa açıklaması
            modelBuilder.Entity<EducationProgram>().Property(x => x.ShortDescription).HasMaxLength(500);

            // Eğitim programı başlığı
            modelBuilder.Entity<EducationProgram>().Property(x => x.Title).HasMaxLength(200);

            // Eğitim programı detaylı açıklaması
            modelBuilder.Entity<EducationProgram>().Property(x => x.Description).HasMaxLength(2000);

            // Eğitim programının birinci maddesi
            modelBuilder.Entity<EducationProgram>().Property(x => x.FirstItem).HasMaxLength(300);

            // Eğitim programının ikinci maddesi
            modelBuilder.Entity<EducationProgram>().Property(x => x.SecondItem).HasMaxLength(300);

            // Eğitim programının üçüncü maddesi
            modelBuilder.Entity<EducationProgram>().Property(x => x.ThirdItem).HasMaxLength(300);

            // Eğitim programının dördüncü maddesi
            modelBuilder.Entity<EducationProgram>().Property(x => x.FourthItem).HasMaxLength(300);

            // Eğitim programı görsel yolu
            modelBuilder.Entity<EducationProgram>().Property(x => x.ImageUrl).HasMaxLength(500);


            // ==================== SERVICE SECTION ====================

            // Hizmetler bölümünün üst başlığı
            modelBuilder.Entity<ServiceSection>().Property(x => x.SectionTitle).HasMaxLength(150);

            // Hizmetler bölümünün üst açıklaması
            modelBuilder.Entity<ServiceSection>().Property(x => x.SectionDescription).HasMaxLength(500);

            // Hizmetler bölümü görsel yolu
            modelBuilder.Entity<ServiceSection>().Property(x => x.ImageUrl).HasMaxLength(500);

            // Hizmetler bölümü küçük başlığı
            modelBuilder.Entity<ServiceSection>().Property(x => x.Subtitle).HasMaxLength(150);

            // Hizmetler bölümü ana başlığı
            modelBuilder.Entity<ServiceSection>().Property(x => x.Title).HasMaxLength(200);

            // Hizmetler bölümü açıklaması
            modelBuilder.Entity<ServiceSection>().Property(x => x.Description).HasMaxLength(1500);


            // ==================== SERVICE CARD ====================

            // Hizmet kartı başlığı
            modelBuilder.Entity<ServiceCard>().Property(x => x.Title).HasMaxLength(150);

            // Hizmet kartı açıklaması
            modelBuilder.Entity<ServiceCard>().Property(x => x.Description).HasMaxLength(500);

            // Hizmet kartı ikonu
            modelBuilder.Entity<ServiceCard>().Property(x => x.Icon).HasMaxLength(100);


            // ==================== CALL TO ACTION ====================

            // CTA küçük başlığı
            modelBuilder.Entity<CallToAction>().Property(x => x.Subtitle).HasMaxLength(150);

            // CTA ana başlığı
            modelBuilder.Entity<CallToAction>().Property(x => x.Title).HasMaxLength(200);

            // CTA açıklaması
            modelBuilder.Entity<CallToAction>().Property(x => x.Description).HasMaxLength(1000);

            // Birinci etiket
            modelBuilder.Entity<CallToAction>().Property(x => x.FirstTag).HasMaxLength(100);

            // İkinci etiket
            modelBuilder.Entity<CallToAction>().Property(x => x.SecondTag).HasMaxLength(100);

            // Üçüncü etiket
            modelBuilder.Entity<CallToAction>().Property(x => x.ThirdTag).HasMaxLength(100);

            // CTA görsel yolu
            modelBuilder.Entity<CallToAction>().Property(x => x.ImageUrl).HasMaxLength(500);

            // CTA buton metni
            modelBuilder.Entity<CallToAction>().Property(x => x.ButtonText).HasMaxLength(100);

            // CTA buton bağlantısı
            modelBuilder.Entity<CallToAction>().Property(x => x.ButtonUrl).HasMaxLength(500);


            // ==================== EDUCATION MODEL ====================

            // Eğitim modeli başlığı
            modelBuilder.Entity<EducationModel>().Property(x => x.Title).HasMaxLength(150);

            // Eğitim modeli açıklaması
            modelBuilder.Entity<EducationModel>().Property(x => x.Description).HasMaxLength(1000);

            // Eğitim modeli ikonu
            modelBuilder.Entity<EducationModel>().Property(x => x.Icon).HasMaxLength(100);

            // Eğitim modelinin birinci özelliği
            modelBuilder.Entity<EducationModel>().Property(x => x.FirstFeature).HasMaxLength(300);

            // Eğitim modelinin ikinci özelliği
            modelBuilder.Entity<EducationModel>().Property(x => x.SecondFeature).HasMaxLength(300);

            // Eğitim modelinin üçüncü özelliği
            modelBuilder.Entity<EducationModel>().Property(x => x.ThirdFeature).HasMaxLength(300);

            // Eğitim modelinin dördüncü özelliği
            modelBuilder.Entity<EducationModel>().Property(x => x.FourthFeature).HasMaxLength(300);


            // ==================== FREQUENTLY ASKED QUESTION ====================

            // Sıkça sorulan soru metni
            modelBuilder.Entity<FrequentlyAskedQuestion>().Property(x => x.Question).HasMaxLength(500);

            // Sıkça sorulan sorunun cevabı
            modelBuilder.Entity<FrequentlyAskedQuestion>().Property(x => x.Answer).HasMaxLength(2000);


            // ==================== FAQ SECTION ====================

            // SSS bilgi kutusu ikonu
            modelBuilder.Entity<FaqSection>().Property(x => x.Icon).HasMaxLength(100);

            // SSS bilgi kutusu başlığı
            modelBuilder.Entity<FaqSection>().Property(x => x.Title).HasMaxLength(150);

            // SSS bilgi kutusu açıklaması
            modelBuilder.Entity<FaqSection>().Property(x => x.Description).HasMaxLength(1000);

            // SSS bilgi kutusu buton metni
            modelBuilder.Entity<FaqSection>().Property(x => x.ButtonText).HasMaxLength(100);

            // SSS bilgi kutusu buton bağlantısı
            modelBuilder.Entity<FaqSection>().Property(x => x.ButtonUrl).HasMaxLength(500);


            // ==================== SITE SETTING ====================

            // Header ve Footer bölümlerinde gösterilecek kurum adı
            modelBuilder.Entity<SiteSetting>().Property(x => x.SiteName).HasMaxLength(150);

            // İletişim bölümü ana başlığı
            modelBuilder.Entity<SiteSetting>().Property(x => x.ContactTitle).HasMaxLength(150);

            // İletişim bölümü açıklaması
            modelBuilder.Entity<SiteSetting>().Property(x => x.ContactDescription).HasMaxLength(1000);

            // İletişim bilgileri başlığı
            modelBuilder.Entity<SiteSetting>().Property(x => x.ContactInfoTitle).HasMaxLength(150);

            // İletişim bilgileri açıklaması
            modelBuilder.Entity<SiteSetting>().Property(x => x.ContactInfoDescription).HasMaxLength(1000);

            // Kurum açık adresi
            modelBuilder.Entity<SiteSetting>().Property(x => x.Address).HasMaxLength(500);

            // Kurum e-posta adresi
            modelBuilder.Entity<SiteSetting>().Property(x => x.Email).HasMaxLength(256);

            // Kurum telefon numarası
            modelBuilder.Entity<SiteSetting>().Property(x => x.PhoneNumber).HasMaxLength(20);

            // Kurum çalışma saatleri
            modelBuilder.Entity<SiteSetting>().Property(x => x.WorkingHours).HasMaxLength(300);

            // Facebook bağlantısı
            modelBuilder.Entity<SiteSetting>().Property(x => x.FacebookUrl).HasMaxLength(500);

            // Instagram bağlantısı
            modelBuilder.Entity<SiteSetting>().Property(x => x.InstagramUrl).HasMaxLength(500);

            // YouTube bağlantısı
            modelBuilder.Entity<SiteSetting>().Property(x => x.YoutubeUrl).HasMaxLength(500);

            // İletişim formu başlığı
            modelBuilder.Entity<SiteSetting>().Property(x => x.ContactFormTitle).HasMaxLength(150);

            // İletişim formu açıklaması
            modelBuilder.Entity<SiteSetting>().Property(x => x.ContactFormDescription).HasMaxLength(1000);


            // ==================== CONTACT MESSAGE ====================

            // Mesaj gönderen kişinin adı ve soyadı
            modelBuilder.Entity<ContactMessage>().Property(x => x.FullName).HasMaxLength(150).IsRequired();

            // Mesaj gönderen kişinin e-posta adresi
            modelBuilder.Entity<ContactMessage>().Property(x => x.Email).HasMaxLength(256).IsRequired();

            // Mesaj gönderen kişinin telefon numarası
            modelBuilder.Entity<ContactMessage>().Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();

            // Mesaj konusu
            modelBuilder.Entity<ContactMessage>().Property(x => x.Subject).HasMaxLength(200).IsRequired();

            // Mesaj içeriği
            modelBuilder.Entity<ContactMessage>().Property(x => x.Message).HasMaxLength(2000).IsRequired();

            // Admin tarafından yazılan cevap metni
            modelBuilder.Entity<ContactMessage>().Property(x => x.ReplyMessage).HasMaxLength(5000);

            // E-posta gönderim durumu
            modelBuilder.Entity<ContactMessage>().Property(x => x.ReplyStatus).HasMaxLength(20).HasDefaultValue("NotStarted").IsRequired();

            // Aynı cevap gönderim işlem kimliğinin tekrar kullanılmasını engeller
            modelBuilder.Entity<ContactMessage>().HasIndex(x => x.ReplyOperationId).IsUnique().HasFilter("[ReplyOperationId] IS NOT NULL");

            // Gelen mesajların tarihe göre listelenmesini hızlandırır
            modelBuilder.Entity<ContactMessage>().HasIndex(x => x.CreatedDate);

            // Okunmamış mesajların listelenmesini hızlandırır
            modelBuilder.Entity<ContactMessage>().HasIndex(x => new { x.IsRead, x.CreatedDate });

            // Cevaplanmamış mesajların listelenmesini hızlandırır
            modelBuilder.Entity<ContactMessage>().HasIndex(x => new { x.IsReplied, x.CreatedDate });
        }
    }
}