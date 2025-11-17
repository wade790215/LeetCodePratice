namespace LeetCodePratice
{
    public class LilyHomework : IMain
    {
        public void Main()
        {
            Homework([2,3,5,1]);
        }

        private void Homework(List<int> arr)
        {
            var desc = arr.OrderDescending();
            var asc = arr.Order();
        }
    }
}