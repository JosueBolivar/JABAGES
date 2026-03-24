using Microsoft.AspNetCore.Mvc;

namespace JABAGES.Web.Helpers
{
    public static class ToastHelper
    {
        public static void Success(Controller controller, string message)
        {
            controller.TempData["ToastMessage"] = message;
            controller.TempData["ToastType"] = "success";
        }

        public static void Error(Controller controller, string message)
        {
            controller.TempData["ToastMessage"] = message;
            controller.TempData["ToastType"] = "error";
        }
    }
}
