namespace GymManagement.Seeder
{
    public static class PlanSeeder
    {
        public static async Task SeedAsync()
        {
            using (var context = new DBContext.GymDBContext())
            {
                if (!context.Plans.Any())
                {
                    var plans = new List<Models.Plan>
                    {
                        new Models.Plan { Name = "Basic Plan",Description="", Price = 300m, Duration =30, IsActiv=true },
                        new Models.Plan { Name = "Standard Plan",Description="", Price = 500m, Duration = 60 ,IsActiv=false},
                        new Models.Plan { Name = "Premium Plan",Description="", Price = 900m, Duration = 90 ,IsActiv=true }
                    };
                    context.Plans.AddRange(plans);
                    await context.SaveChangesAsync();
                }
            }
        }

    }
}
