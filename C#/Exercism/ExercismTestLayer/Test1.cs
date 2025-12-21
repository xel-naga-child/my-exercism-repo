using Exercism.Medium;

namespace ExercismTestLayer
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
        }


        [TestMethod]
        public void SublistTest()
        {
            //List<int> listOne = [1, 2, 5];
            //List<int> listTwo = [0, 1, 2, 3, 1, 2, 5, 6];

            //List<int> listOne = [0, 1, 2, 3, 4, 5];
            //List<int> listTwo = [2, 3];

            //List<int> listOne = [1, 3];
            //List<int> listTwo = [1, 2, 3];

            List<int> listOne = [1, 0, 1];
            List<int> listTwo = [10, 1];

            var result = Sublist.Classify(listOne, listTwo);
            Assert.Equals(SublistType.Sublist, Sublist.Classify(listOne, listTwo));
        }
    }
}
