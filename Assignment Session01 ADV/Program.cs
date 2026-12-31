using System.Net.Http.Headers;

namespace Assignment_Session01_ADV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
            What is a generic class? Why use generics?
            type parameter (T) هو كلاس بيتشغل على انواع مختلفه للداتا باستخدام ال 
            الاستخدام:
            نستخدم نفس الكود مع أنواع مختلفة 
            ونتأكد إن نوع البيانات صح ونقلل تكرار الكود
            */
            #endregion

            #region Q2
            /*Write a generic class Container<T> with Add and Get methods? */
            var names = new Container<string>();
            names.Add("Shahd");
            Console.WriteLine(names.Get(0));

            var numbers = new Container<int>();
            numbers.Add(10);
            Console.WriteLine(numbers.Get(0));

            #endregion

            #region Q3
            var Pair = new Pair<int,string>(1, "shahd");
            Console.WriteLine(Pair);
            #endregion


            #region Q4
            // What is a generic method? Write Swap<T> method.
            // ميثود ليها type parameter خاص بيها، والـ compiler غالبا بيستنتجه لوحده.
            // لازم ref عشان التبديل يأثر على المتغيرات الأصلية. الحل في Utilities.cs
            {
                int a = 1, b = 2;
                Utilities.Swap(ref a, ref b);
                Console.WriteLine($"{a} {b}");
            }
            #endregion

            #region Q5
            //Write a generic method FindMax<T> that finds maximum value.
            // محتاجين where T : IComparable<T> عشان نقدر نقارن. الحل في Utilities.cs
            {
                Console.WriteLine(Utilities.FindMax(new[] { 3, 9, 5 }));
            }
            #endregion

            #region Q6
            // What is a generic interface? Write IRepository<T>.
            // interface ليه type parameter، فبنعرف عقد واحد يتطبق على أي نوع. 
            { 
                IRepository<Product> repo = new Repository<Product>();
                repo.Add(new Product { Id = 1, Name = "Pen" });
                Console.WriteLine(repo.GetById(1)?.Name);
            }
            #endregion

            #region Q7
            //What is the 'struct' constraint? Write an example.
            // where T : struct يعني T لازم يكون value type غير nullable زي int و DateTime.
            {
                var box = new ValueBox<int> { Value = 5 };
                Console.WriteLine(box.Value);
            }
            #endregion

            #region Q8
            //What is the 'class' constraint? Write an example.
            // where T : class يعني T لازم reference type زي string أو أي كلاس.
            {
                var refBox = new ReferenceBox<string> { Value = "Hi" };
                Console.WriteLine(refBox.HasValue);
            }
            #endregion

            #region Q9
            //What is the 'new()' constraint? Write an example.
            // T لازم يكون عنده public parameterless constructor، ولازم new() يتكتب آخر القيود. 
            {
                Product p = new Factory<Product>().Create();
                Console.WriteLine(p.Id);
            }
            #endregion

            #region Q10
            // What is the interface constraint? Write an example.
            // بيضمن إن ميثودات الـ interface متاحة على T.
            {
                Console.WriteLine(new MaxComparer<int>().Max(4, 7));
            }
            #endregion

            #region Q11
            //What is the base class constraint? Write an example.
            // where T : Animal يعني T هو Animal أو وارث منه، فنقدر نستخدم أعضاءه. 
            {
                var shelter = new AnimalShelter<Dog>();
                shelter.Add(new Dog());
                shelter.MakeSounds();
            }
            #endregion

            #region Q12
            // How do you apply multiple constraints? Write an example.
            // بنفصلهم بفاصلة بالترتيب: class أو struct أو الكلاس الأب، بعدين الـ interfaces، وآخر حاجة new().
            // struct مينفعش تتجمع مع new() لأنها متضمناها. 
            {
                var products = new Repository<Product>();
                Console.WriteLine(products.CreateEmpty().Id);
            }
            #endregion

            #region Q13
            //What does the 'default' keyword do in generics?
            // بترجع القيمة الافتراضية للنوع: null للـ reference types، و 0 للأرقام، و false للـ bool.
            {
                Console.WriteLine(default(int));
                Console.WriteLine(default(string) == null);
            }
            #endregion

            #region Q14
            //Write a SafeList<T> that returns default when the index is invalid.
            // بنتأكد إن الـ index بين 0 و Count-1.
            {
                var safe = new SafeList<int>();
                safe.Add(8);
                Console.WriteLine(safe.Get(100)); 
            }
            #endregion
        }
    }
}
