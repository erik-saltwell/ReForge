namespace ReScribe.Core.Models;

/// <include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="MemberDocId"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/param[@name='MemberDocId']/*" /></param>
/// <param name="CanonicalTargetCode"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/param[@name='CanonicalTargetCode']/*" /></param>
/// <param name="CanonicalExistingXml"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/param[@name='CanonicalExistingXml']/*" /></param>
/// <param name="PromptPayload"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/param[@name='PromptPayload']/*" /></param>
/// <param name="SortedDependencyEntries"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/param[@name='SortedDependencyEntries']/*" /></param>
/// <param name="WasTruncatedForBudget"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='d4e3c8538e4b4028']/documentation/param[@name='WasTruncatedForBudget']/*" /></param>
public sealed record ContextPacket(
    string MemberDocId,
    string CanonicalTargetCode,
    string CanonicalExistingXml,
    string PromptPayload,
    IReadOnlyList<string> SortedDependencyEntries,
    bool WasTruncatedForBudget);

/// <include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='6b8034c9c1934904']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="AffirmationCodeHash"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='6b8034c9c1934904']/documentation/param[@name='AffirmationCodeHash']/*" /></param>
/// <param name="LlmCacheKey"><include file="ContextAndHashModels.rescribe.xml" path="doc/members/member[@id='6b8034c9c1934904']/documentation/param[@name='LlmCacheKey']/*" /></param>
public sealed record MemberHashes(
    string AffirmationCodeHash,
    string LlmCacheKey);
