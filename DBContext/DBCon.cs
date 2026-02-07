using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebAPI.Models;

namespace WebAPI.DBContext
{
    public class DBCon : DbContext
    {
        public DBCon() : base("DBConString")
        { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var Migration = Convert.ToBoolean(ConfigurationManager.AppSettings["Migration"]);
            if (Migration)
            {
                Database.SetInitializer<DBCon>(new MigrateDatabaseToLatestVersion<DBCon, WebAPI.Migrations.Configuration>());
            }
            else
            {
                Database.SetInitializer<DBCon>(new CreateDatabaseIfNotExists<DBCon>());
            }
        }

        public DbSet<ToDoItem>  ToDoItems { get; set; }
    }
}