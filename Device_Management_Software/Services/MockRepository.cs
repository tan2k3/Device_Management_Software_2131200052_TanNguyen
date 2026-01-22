using Device_Management_Software.Models;

namespace Device_Management_Software.Services
{
    public class MockRepository : IDeviceRepository
    {
        private static List<Device> _devices = new List<Device>();
        private static List<Category> _categories = new List<Category>();
        private static List<User> _users = new List<User>();

        public MockRepository()
        {
            if (!_categories.Any())
            {
                _categories.Add(new Category { Id = 1, Name = "Laptop", Description = "Portable personal computer" });
                _categories.Add(new Category { Id = 2, Name = "Desktop PC", Description = "Fixed workstation for office use" });
                _categories.Add(new Category { Id = 3, Name = "Printer", Description = "Office laser and inkjet printers" });
                _categories.Add(new Category { Id = 4, Name = "Projector", Description = "Meeting room display equipment" });
                _categories.Add(new Category { Id = 5, Name = "Tablet", Description = "Touchscreen handheld devices" });
            }

            if (!_devices.Any())
            {
                _devices.Add(new Device { Id = 1, Name = "Dell XPS 13", Code = "LAP-001", Status = DeviceStatus.InUse, CategoryId = 1, CategoryName = "Laptop", DateOfEntry = DateTime.Now.AddMonths(-12) });
                _devices.Add(new Device { Id = 2, Name = "MacBook Pro M2", Code = "LAP-002", Status = DeviceStatus.InUse, CategoryId = 1, CategoryName = "Laptop", DateOfEntry = DateTime.Now.AddMonths(-6) });
                _devices.Add(new Device { Id = 3, Name = "ThinkPad X1 Carbon", Code = "LAP-003", Status = DeviceStatus.UnderMaintenance, CategoryId = 1, CategoryName = "Laptop", DateOfEntry = DateTime.Now.AddMonths(-24) });
                _devices.Add(new Device { Id = 4, Name = "Dell OptiPlex 7000", Code = "PC-101", Status = DeviceStatus.InUse, CategoryId = 2, CategoryName = "Desktop PC", DateOfEntry = DateTime.Now.AddMonths(-8) });
                _devices.Add(new Device { Id = 5, Name = "HP EliteDesk", Code = "PC-102", Status = DeviceStatus.Broken, CategoryId = 2, CategoryName = "Desktop PC", DateOfEntry = DateTime.Now.AddMonths(-36) });
                _devices.Add(new Device { Id = 6, Name = "Canon ImageClass", Code = "PRT-201", Status = DeviceStatus.InUse, CategoryId = 3, CategoryName = "Printer", DateOfEntry = DateTime.Now.AddMonths(-2) });
                _devices.Add(new Device { Id = 7, Name = "Epson Projector 4K", Code = "PRO-301", Status = DeviceStatus.InUse, CategoryId = 4, CategoryName = "Projector", DateOfEntry = DateTime.Now.AddMonths(-5) });
                _devices.Add(new Device { Id = 8, Name = "iPad Pro 12.9", Code = "TAB-401", Status = DeviceStatus.InUse, CategoryId = 5, CategoryName = "Tablet", DateOfEntry = DateTime.Now.AddMonths(-1) });
            }

            if (!_users.Any())
            {
                _users.Add(new User { Id = 1, FullName = "Tan2k3", Email = "tan2k3@gmail.com", PhoneNumber = "123-456-7890" });
                _users.Add(new User { Id = 2, FullName = "Tan2k4", Email = "tan2k4@gmail.com", PhoneNumber = "098-765-4321" });
                _users.Add(new User { Id = 3, FullName = "Tan2k5", Email = "tan2k5@gmail.com", PhoneNumber = "555-123-4567" });
            }
        }

        public List<Device> GetDevices(string search, DeviceStatus? status, int? categoryId)
        {
            var query = _devices.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(d => d.Name.ToLower().Contains(search) || d.Code.ToLower().Contains(search));
            }

            if (status.HasValue)
            {
                query = query.Where(d => d.Status == status.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(d => d.CategoryId == categoryId.Value);
            }
            return query.OrderByDescending(d => d.Id).ToList();
        }

        public Device GetDeviceById(int id) => _devices.FirstOrDefault(d => d.Id == id);

        public void AddDevice(Device device)
        {
            device.Id = _devices.Any() ? _devices.Max(d => d.Id) + 1 : 1;
            var cat = _categories.FirstOrDefault(c => c.Id == device.CategoryId);
            device.CategoryName = cat?.Name ?? "Unknown";

            _devices.Add(device);
        }

        public void UpdateDevice(Device device)
        {
            var existing = GetDeviceById(device.Id);
            if (existing != null)
            {
                existing.Name = device.Name;
                existing.Code = device.Code;
                existing.Status = device.Status;
                existing.DateOfEntry = device.DateOfEntry;
                existing.CategoryId = device.CategoryId;

                var cat = _categories.FirstOrDefault(c => c.Id == device.CategoryId);
                existing.CategoryName = cat?.Name ?? "Unknown";
            }
        }

        public void DeleteDevice(int id)
        {
            var item = GetDeviceById(id);
            if (item != null) _devices.Remove(item);
        }

        public List<Category> GetCategories() => _categories;
        public List<User> GetUsers() => _users;
        public User GetUserById(int id) => _users.FirstOrDefault(u => u.Id == id);

        public void AddUser(User user)
        {
            user.Id = _users.Any() ? _users.Max(u => u.Id) + 1 : 1;
            _users.Add(user);
        }

        public void UpdateUser(User user)
        {
            var existing = GetUserById(user.Id);
            if (existing != null)
            {
                existing.FullName = user.FullName;
                existing.Email = user.Email;
                existing.PhoneNumber = user.PhoneNumber;
            }
        }

        public void DeleteUser(int id)
        {
            var item = GetUserById(id);
            if (item != null) _users.Remove(item);
        }
    }
}