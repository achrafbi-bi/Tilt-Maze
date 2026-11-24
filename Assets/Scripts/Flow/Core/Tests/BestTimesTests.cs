using NUnit.Framework;
namespace TiltMaze.Tests
{
    public class BestTimesTests
    {
        [Test]
        public void NoRecordAtStart() => Assert.IsNull(new BestTimes(3).Get(1));

        [Test]
        public void FirstTimeIsARecord()
        {
            var best = new BestTimes(3);
            Assert.IsTrue(best.TrySubmit(1, 42.5f));
            Assert.AreEqual(42.5f, best.Get(1).Value);
        }

        [Test]
        public void SlowerTimeIsNotARecord()
        {
            var best = new BestTimes(3);
            best.TrySubmit(1, 40f);
            Assert.IsFalse(best.TrySubmit(1, 41f));
            Assert.AreEqual(40f, best.Get(1).Value);
        }

        [Test]
        public void EqualTimeIsNotARecord()
        {
            var best = new BestTimes(3);
            best.TrySubmit(1, 40f);
            Assert.IsFalse(best.TrySubmit(1, 40f));
        }

        [Test]
        public void FasterTimeReplacesRecord()
        {
            var best = new BestTimes(3);
            best.TrySubmit(1, 40f);
            Assert.IsTrue(best.TrySubmit(1, 39.9f));
            Assert.AreEqual(39.9f, best.Get(1).Value);
        }

        [Test]
        public void LevelsAreIndependent()
        {
            var best = new BestTimes(3);
            best.TrySubmit(2, 30f);
            Assert.IsNull(best.Get(1));
            Assert.IsNull(best.Get(3));
        }

        [Test]
        public void InvalidTimesAreRejected()
        {
            var best = new BestTimes(3);
            Assert.IsFalse(best.TrySubmit(1, 0f));
            Assert.IsFalse(best.TrySubmit(1, -5f));
            Assert.IsFalse(best.TrySubmit(1, float.NaN));
            Assert.IsNull(best.Get(1));
        }

        [Test]
        public void TimeFormatExamples()
        {
            Assert.AreEqual("01:05.25", TimeFormat.Format(65.25f));
            Assert.AreEqual("00:00.00", TimeFormat.Format(0f));
            Assert.AreEqual("--:--", TimeFormat.Format(null));
        }
    }
}