namespace DAO.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tree : DbMigration
    {
        public override void Up()
        {
            RenameColumn(table: "dbo.User", name: "UserCategory_Id", newName: "UserCategoryId");
            RenameIndex(table: "dbo.User", name: "IX_UserCategory_Id", newName: "IX_UserCategoryId");
        }
        
        public override void Down()
        {
            RenameIndex(table: "dbo.User", name: "IX_UserCategoryId", newName: "IX_UserCategory_Id");
            RenameColumn(table: "dbo.User", name: "UserCategoryId", newName: "UserCategory_Id");
        }
    }
}
