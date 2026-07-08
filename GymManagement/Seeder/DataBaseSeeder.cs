namespace GymManagement.Seeder
{
    public static class DataBaseSeeder
    {
        public static async Task SeesAllData() 
        { 
            await PlanSeeder.SeedAsync();

        }
    }
}
