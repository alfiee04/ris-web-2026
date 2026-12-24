using Antrakt.Models;
using Antrakt.Auth;
using Microsoft.EntityFrameworkCore;
namespace Antrakt.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<BookingStatus> BookingStatuses => Set<BookingStatus>();
    protected override void OnModelCreating(ModelBuilder m)
    {
        m.HasSequence<long>("booking_number_seq").StartsAt(1000);
        var e=m.Entity<Event>();
        e.ToTable("events"); e.HasKey(x=>x.Id);
        e.Property(x=>x.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue:100);
        e.Property(x=>x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        e.Property(x=>x.StartsAt).HasColumnName("starts_at");
        var r=m.Entity<Role>();
        r.ToTable("roles");
        r.HasKey(x=>x.Code);
        r.Property(x=>x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
        r.Property(x=>x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
        r.HasData(
            new Role{Code="Administrator",Name="Администратор"},
            new Role{Code="Cashier",Name="Кассир"},
            new Role{Code="Manager",Name="Руководитель"});
        var bs=m.Entity<BookingStatus>();
        bs.ToTable("booking_statuses");
        bs.HasKey(x=>x.Code);
        bs.Property(x=>x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
        bs.Property(x=>x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
        bs.HasData(
            new BookingStatus{Code="New",Name="Новая бронь"},
            new BookingStatus{Code="InProgress",Name="В обработке"},
            new BookingStatus{Code="Closed",Name="Билеты оформлены"},
            new BookingStatus{Code="Cancelled",Name="Отменена"});
        var u=m.Entity<User>();
        u.ToTable("users");
        u.HasKey(x=>x.Id);
        u.Property(x=>x.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue:100);
        u.Property(x=>x.Login).HasColumnName("login").HasMaxLength(80).IsRequired();
        u.HasIndex(x=>x.Login).IsUnique().HasDatabaseName("users_login_key");
        u.Property(x=>x.PasswordHash).HasColumnName("password_hash").HasMaxLength(256).IsRequired();
        u.Property(x=>x.Role).HasColumnName("role").HasMaxLength(20).IsRequired();
        u.HasOne<Role>().WithMany().HasForeignKey(x=>x.Role).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_users_roles_role");
        u.HasIndex(x=>x.Role).HasDatabaseName("users_role_idx");
        var b=m.Entity<Booking>();
        b.ToTable("bookings",t=>{
            t.HasCheckConstraint("ck_bookings_title","char_length(btrim(title)) BETWEEN 5 AND 80");
            t.HasCheckConstraint("ck_bookings_description","char_length(btrim(description)) BETWEEN 10 AND 500");
        });
        b.HasKey(x=>x.Id);
        b.Property(x=>x.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue:100);
        b.Property(x=>x.Number).HasColumnName("number").HasMaxLength(20).IsRequired().HasDefaultValueSql("('BR-' || nextval('booking_number_seq')::text)");
        b.HasIndex(x=>x.Number).IsUnique().HasDatabaseName("bookings_number_key");
        b.Property(x=>x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
        b.Property(x=>x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
        b.Property(x=>x.EventId).HasColumnName("event_id");
        b.Property(x=>x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("New").IsRequired().IsConcurrencyToken();
        b.Property(x=>x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        b.Property(x=>x.CreatedByUserId).HasColumnName("created_by_user_id");
        b.Property(x=>x.AssigneeUserId).HasColumnName("assignee_user_id").IsConcurrencyToken();
        b.HasOne<BookingStatus>().WithMany().HasForeignKey(x=>x.Status).OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_bookings_booking_statuses_status");
        b.HasOne<Event>().WithMany().HasForeignKey(x=>x.EventId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x=>x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x=>x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x=>x.EventId).HasDatabaseName("bookings_event_id_idx");
        b.HasIndex(x=>x.Status).HasDatabaseName("bookings_status_idx");
        b.HasIndex(x=>x.CreatedByUserId).HasDatabaseName("bookings_created_by_user_id_idx");
        b.HasIndex(x=>x.AssigneeUserId).HasDatabaseName("bookings_assignee_user_id_idx");
        static DateTime At(int year,int month,int day,int hour)=>new(year,month,day,hour,0,0,DateTimeKind.Utc);
        e.HasData(
            new Event{Id=1,Name="Вечерний спектакль",StartsAt=At(2027,1,15,16)},
            new Event{Id=2,Name="Джазовый концерт",StartsAt=At(2027,1,18,17)},
            new Event{Id=3,Name="Классический концерт",StartsAt=At(2027,1,23,15)});
        u.HasData(
            new User{Id=1,Login="admin",Role="Administrator",PasswordHash=DemoSeedHashes.Admin},
            new User{Id=2,Login="cashier",Role="Cashier",PasswordHash=DemoSeedHashes.Cashier},
            new User{Id=3,Login="cashier2",Role="Cashier",PasswordHash=DemoSeedHashes.Cashier2},
            new User{Id=4,Login="manager",Role="Manager",PasswordHash=DemoSeedHashes.Manager});
        b.HasData(
            new Booking{Id=1,Number="BR-0001",Title="Бронь на вечер спектакля",Description="Два места рядом на вечернем спектакле.",EventId=1,Status="New",CreatedAt=At(2026,12,1,7),CreatedByUserId=1},
            new Booking{Id=2,Number="BR-0002",Title="Бронь на джазовый концерт",Description="Один билет, предпочтительно партер.",EventId=2,Status="InProgress",CreatedAt=At(2026,12,2,8),CreatedByUserId=1,AssigneeUserId=2},
            new Booking{Id=3,Number="BR-0003",Title="Бронь на классический концерт",Description="Два билета на классический концерт.",EventId=3,Status="Closed",CreatedAt=At(2026,12,3,9),CreatedByUserId=1,AssigneeUserId=2},
            new Booking{Id=4,Number="BR-0004",Title="Отменённая бронь на спектакль",Description="Посетитель перенёс свой визит.",EventId=1,Status="Cancelled",CreatedAt=At(2026,12,4,10),CreatedByUserId=1,AssigneeUserId=3});
    }
}
