namespace fireApp.Services;

public interface IServiceManagement
{
    public void SendEmail();

    public void UpdateDatabase();

    public void GenerateMerchandise();

    void syncData();
}