using PersonalExpenseTracker.Services;
using PersonalExpenseTracker.Utilities;

namespace PersonalExpenseTracker.UI
{
    public class CategoryMenu
    {
        private readonly CategoryService _service;

        public CategoryMenu(CategoryService service)
        {
            _service = service;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Category Management =====");
                Console.WriteLine("1. View Categories");
                Console.WriteLine("2. Add Category");
                Console.WriteLine("3. Edit Category");
                Console.WriteLine("4. Delete Category");
                Console.WriteLine("0. Back");

                int choice = ConsoleHelper.ReadInt("\nChoose an option: ");

                switch (choice)
                {
                    case 1: ViewCategories(); break;
                    case 2: AddCategory(); break;
                    case 3: EditCategory(); break;
                    case 4: DeleteCategory(); break;
                    case 0: return;
                    default:
                        ConsoleHelper.ShowMessage(false, "Invalid option.");
                        ConsoleHelper.Pause();
                        break;
                }
            }
        }

        private void ViewCategories()
        {
            Console.WriteLine("\n--- All Categories ---");
            var categories = _service.GetAllCategories();

            if (categories.Count == 0)
                Console.WriteLine("No categories found.");
            else
                foreach (var c in categories)
                    Console.WriteLine(c);

            ConsoleHelper.Pause();
        }

        private void AddCategory()
        {
            string name = ConsoleHelper.ReadString("\nEnter category name: ");
            var (success, message) = _service.AddCategory(name);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        private void EditCategory()
        {
            ViewCategoriesList();
            int id = ConsoleHelper.ReadInt("\nEnter category ID to edit: ");
            string newName = ConsoleHelper.ReadString("Enter new name: ");
            var (success, message) = _service.UpdateCategory(id, newName);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        private void DeleteCategory()
        {
            ViewCategoriesList();
            int id = ConsoleHelper.ReadInt("\nEnter category ID to delete: ");
            var (success, message) = _service.DeleteCategory(id);
            ConsoleHelper.ShowMessage(success, message);
            ConsoleHelper.Pause();
        }

        private void ViewCategoriesList()
        {
            Console.WriteLine();
            foreach (var c in _service.GetAllCategories())
                Console.WriteLine(c);
        }
    }
}