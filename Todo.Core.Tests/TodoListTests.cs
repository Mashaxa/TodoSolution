using System;
using System.IO;
using System.Linq;
using Todo.Core;
using Xunit;

namespace Todo.Core.Tests
{
    public class TodoListTests
    {
        [Fact]
        public void Add_IncreasesCount()
        {
            var list = new TodoList();
            list.Add(" task ");
            Assert.Equal(1, list.Count);
            Assert.Equal("task", list.Items.First().Title);
        }

        [Fact]
        public void Remove_ById_Works()
        {
            var list = new TodoList();
            var item = list.Add("a");
            Assert.True(list.Remove(item.Id));
            Assert.Equal(0, list.Count);
        }

        [Fact]
        public void Find_ReturnsMatches()
        {
            var list = new TodoList();
            list.Add("Buy milk");
            list.Add("Read book");
            var found = list.Find("buy").ToList();
            Assert.Single(found);
            Assert.Equal("Buy milk", found[0].Title);
        }

        [Fact]
        public void SaveAndLoad_PreservesItemsAndStatus()
        {
            var tempFile = Path.Combine(Path.GetTempPath(), $"todos_{Guid.NewGuid()}.json");

            try
            {
                var list = new TodoList();
                var first = list.Add("Buy milk");
                first.MarkDone();
                var second = list.Add("Write tests");

                list.Save(tempFile);
                Assert.True(File.Exists(tempFile));

                var loadedList = new TodoList();
                loadedList.Load(tempFile);

                Assert.Equal(2, loadedList.Count);
                Assert.Equal(first.Id, loadedList.Items[0].Id);
                Assert.Equal("Buy milk", loadedList.Items[0].Title);
                Assert.True(loadedList.Items[0].IsDone);

                Assert.Equal(second.Id, loadedList.Items[1].Id);
                Assert.Equal("Write tests", loadedList.Items[1].Title);
                Assert.False(loadedList.Items[1].IsDone);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }
}