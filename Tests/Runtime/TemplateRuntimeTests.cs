using NUnit.Framework;

namespace HTDA.Framework.FSM.Tests
{
    public class TemplateRuntimeTests
    {
        [Test]
        public void PackageInfo_Name_IsNotEmpty()
        {
            Assert.IsFalse(string.IsNullOrEmpty(HTDA.Framework.FSM.PackageInfo.Name));
        }
    }
}