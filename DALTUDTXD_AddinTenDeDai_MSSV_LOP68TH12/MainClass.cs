using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Reflection;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12
{
    public class MainClass:IExternalApplication
    { // Both OnStartup and OnShutdown must be implemented as public method
        public Result OnStartup(UIControlledApplication application)
        {
            //Add a new ribbon tab
            application.CreateRibbonTab("DALTUDTXD68TH12");
            // Add a new ribbon panel
            RibbonPanel ribbonPanel = application.CreateRibbonPanel("DALTUDTXD68TH12","chào revit");

            // Create a push button to trigger a command add it to the ribbon panel.
            string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;
            PushButtonData buttonData = new PushButtonData("cmdHelloWorld",
               "Hello World", thisAssemblyPath, "DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12.ExternarComand.HelloWorldCommand");

            PushButton pushButton = ribbonPanel.AddItem(buttonData) as PushButton;

            // Optionally, other properties may be assigned to the button
            // a) tool-tip
            pushButton.ToolTip = "Say hello to the entire world.";

            // b) large bitmap
            Uri uriImage = new Uri(@"E:\vs26\DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12\DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12\Assets\Icons\Cut_16px.png");
            BitmapImage largeImage = new BitmapImage(uriImage);
            pushButton.LargeImage = largeImage;

            // Add a new ribbon panel
            RibbonPanel ribbonPanel1 = application.CreateRibbonPanel("DALTUDTXD68TH12", "thép");
            //tạo nút button nhập thông số của các cấu kiện thép
            PushButtonData buttonData_CauKienThep = new PushButtonData("cmddata_caukienthep",
              "Steels", thisAssemblyPath, "DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12.ExternarComand.InformationSteels");
            PushButton pushButton1 = ribbonPanel.AddItem(buttonData_CauKienThep) as PushButton;

            // Optionally, other properties may be assigned to the button
            // a) tool-tip
            pushButton.ToolTip = "Say hello to the entire world.";

            // b) large bitmap
            Uri uriImage1 = new Uri(@"E:\vs26\DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12\DALTUDTXD_AddinTenDeDai_MSSV_LOP68TH12\Assets\Icons\Cut_16px.png");
            BitmapImage largeImage1 = new BitmapImage(uriImage);
            pushButton.LargeImage = largeImage1;

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            // nothing to clean up in this simple case
            return Result.Succeeded;
        }
    }
}

