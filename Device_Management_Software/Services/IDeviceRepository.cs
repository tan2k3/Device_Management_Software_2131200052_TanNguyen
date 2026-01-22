using Device_Management_Software.Models;

namespace Device_Management_Software.Services
{
    public interface IDeviceRepository
    {
        // Devices
        List<Device> GetDevices(string search, DeviceStatus? status, int? categoryId);
        Device GetDeviceById(int id);
        void AddDevice(Device device);
        void UpdateDevice(Device device);
        void DeleteDevice(int id);
        List<Category> GetCategories();
        List<User> GetUsers();
        User GetUserById(int id);
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(int id);
    }
}
