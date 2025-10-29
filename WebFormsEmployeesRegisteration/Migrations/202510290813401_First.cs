namespace WebFormsEmployeesRegisteration.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class First : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FirstName = c.String(nullable: false, maxLength: 100),
                        LastName = c.String(nullable: false, maxLength: 100),
                        Age = c.Int(),
                        Phone = c.String(maxLength: 30),
                        Gender = c.String(maxLength: 20),
                        Email = c.String(maxLength: 150),
                        Qualification = c.String(maxLength: 50),
                        FilePath = c.String(maxLength: 300),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Employees");
        }
    }
}
