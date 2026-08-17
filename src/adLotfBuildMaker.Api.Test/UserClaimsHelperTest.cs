using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using adLotfBuildMaker.Api.Data;
using Moq;

namespace adLotfBuildMaker.Api.Test;

public class UserClaimsHelperTest
{
    [SetUp]
    public void Setup()
    {
        _wikiUserEmailClaim = new Claim(
              type: JwtRegisteredClaimNames.Email
            , value: "bb@bb.bb"
        );
        _wikiEditorUserClaims = 
        [
              _wikiUserEmailClaim
            , new Claim(
                type: "realm_access", 
                value: _realmRolesPrivileged
            )
        ];

        _wikiEditorUser = new Mock<ClaimsPrincipal>();
        _wikiEditorUser
            .Setup(wikiUser => wikiUser.Claims)
            .Returns(_wikiEditorUserClaims);
        _wikiEditorUser
            .Setup(user => user.FindFirst(It.IsAny<string>()))
            .Returns(_wikiUserEmailClaim);
            

        _regularUserEmailClaim = new Claim(
              type: JwtRegisteredClaimNames.Email
            , value: "aa@aa.aa"
        );
        _regularUserClaims = 
        [
              _regularUserEmailClaim
            , new Claim(
                type: "realm_access"
                , value: _realmRolesRegular
            )
        ];
        _regularUser = new Mock<ClaimsPrincipal>();
        _regularUser
            .Setup(regularUser => regularUser.Claims)
            .Returns(_regularUserClaims);
        _regularUser
            .Setup(user => user.FindFirst(It.IsAny<string>()))
            .Returns(_regularUserEmailClaim);


        _emptyClaimsBadUser = new Mock<ClaimsPrincipal>();
        _emptyClaimsBadUser
            .Setup(regularUser => regularUser.Claims)
            .Returns([]);
        _emptyClaimsBadUser
            .Setup(user => user.FindFirst(It.IsAny<string>()))
            .Returns(_claimNotFound);

        var badUserEmailClaim = new Claim(
              type: JwtRegisteredClaimNames.Email
            , value: "qq@qq.qq"
        );
        _badUserWithEmail = new Mock<ClaimsPrincipal>();
        _badUserWithEmail
            .Setup(regularUser => regularUser.Claims)
            .Returns([badUserEmailClaim]);
        _badUserWithEmail
            .Setup(user => user.FindFirst(It.IsAny<string>()))
            .Returns(badUserEmailClaim);
    }

    [TearDown]
    public void TearDown()
    {
        _wikiUserEmailClaim = null;
        _wikiEditorUserClaims = null;
        _wikiEditorUser = null;

        _regularUserEmailClaim = null;
        _regularUserClaims = null;
        _regularUser = null;        
        
        _emptyClaimsBadUser = null;
    }

    [Test]
    public void TestRegularUserHasValidLogin()
    {
        Assert.That(
              UserClaimsHelper.CheckIsUserLoginValid(_regularUser!.Object)
            , Is.True
        );
    }

    [Test]
    public void TestWikiUserHasValidLogin()
    {
        Assert.That(
              UserClaimsHelper.CheckIsUserLoginValid(_wikiEditorUser!.Object)
            , Is.True    
        );
    }

    [Test]
    public void TestEmptyClaimsUserFailsEmailValidation()
    {
        Assert.That(
              UserClaimsHelper.CheckIsUserLoginValid(_emptyClaimsBadUser!.Object)
            , Is.False    
        );
    }

    [Test]
    public void TestNullUserFailsEmailValidation()
    {
        Assert.That(
              UserClaimsHelper.CheckIsUserLoginValid(null)
            , Is.False    
        );
    }

    [Test]
    public void TestWikiUserHasWikiAccessGranted()
    {
        Assert.That(
              UserClaimsHelper.CheckIsWikiAccessGranted(_wikiEditorUser!.Object)
            , Is.True    
        );
    }

    [Test]
    public void TestWikiUserHasBuildsAccessGranted()
    {
        Assert.That(
              UserClaimsHelper.CheckIsBuildsAccessGranted(_wikiEditorUser!.Object)
            , Is.True    
        );
    }

    [Test]
    public void TestRegularUserDeniedWikiAccess()
    {
        Assert.That(
              UserClaimsHelper.CheckIsWikiAccessGranted(_regularUser!.Object)
            , Is.False    
        );
    }

    [Test]
    public void TestRegularUserHasBuildsAccessGranted()
    {
        Assert.That(
              UserClaimsHelper.CheckIsBuildsAccessGranted(_regularUser!.Object)
            , Is.True    
        );
    }

    [Test]
    public void TestUserWithoutRealmAccessClaimDeniedWikiAccess()
    {
        Assert.That(
              UserClaimsHelper.CheckIsWikiAccessGranted(_badUserWithEmail!.Object)
            , Is.False    
        );
    }

    [Test]
    public void TestUserWithoutRealmAccessClaimDeniedBuildsAccess()
    {
        Assert.That(
              UserClaimsHelper.CheckIsBuildsAccessGranted(_badUserWithEmail!.Object)
            , Is.False    
        );
    }


    // lang=json
    private const string _realmRolesPrivileged = 
"""
{
    "roles":[
        "default-roles-adlotfbuildmaker"
        ,"offline_access"
        ,"adlotf_wiki_role_r"
        ,"uma_authorization"
        ,"adlotf_builds_role_r"
    ]
}
""";
    private Mock<ClaimsPrincipal>? _wikiEditorUser;
    private Claim _wikiUserEmailClaim;
    private Claim[] _wikiEditorUserClaims;

// lang=json
    private const string _realmRolesRegular = 
"""
{
    "roles":[
        "default-roles-adlotfbuildmaker"
        ,"offline_access"
        ,"uma_authorization"
        ,"adlotf_builds_role_r"
    ]
}
""";
    private Mock<ClaimsPrincipal>? _regularUser;
    private Claim _regularUserEmailClaim;
    private Claim[] _regularUserClaims;


    private Mock<ClaimsPrincipal>? _emptyClaimsBadUser;
    private static Claim? _claimNotFound = null;


    private Mock<ClaimsPrincipal>? _badUserWithEmail;
}
