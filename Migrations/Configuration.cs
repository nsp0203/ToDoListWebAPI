namespace WebAPI.Migrations
{
    using System;
    using System.Configuration;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using WebAPI.DBContext;

    internal sealed class Configuration : DbMigrationsConfiguration<WebAPI.DBContext.DBCon>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["Migration"]);
            AutomaticMigrationDataLossAllowed = Convert.ToBoolean(ConfigurationManager.AppSettings["Migration"]);
        }

        protected override void Seed(WebAPI.DBContext.DBCon context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
