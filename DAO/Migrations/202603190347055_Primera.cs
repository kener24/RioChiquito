namespace DAO.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Primera : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserName = c.String(nullable: false, maxLength: 60),
                        Password = c.String(nullable: false, maxLength: 60),
                        Name = c.String(nullable: false, maxLength: 60),
                        Phone = c.String(nullable: false, maxLength: 60),
                        Email = c.String(nullable: false, maxLength: 60),
                        UserCategory_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.UserCategory", t => t.UserCategory_Id, cascadeDelete: true)
                .Index(t => t.UserCategory_Id);
            
            CreateTable(
                "dbo.UserCategory",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Description = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.User", "UserCategory_Id", "dbo.UserCategory");
            DropIndex("dbo.User", new[] { "UserCategory_Id" });
            DropTable("dbo.UserCategory");
            DropTable("dbo.User");
        }
    }
}
