"""Produce seven isolated fixture trees. Call this script only outside participant sessions."""
from pathlib import Path
from textwrap import dedent
from html import escape
from os.path import relpath

HERE = Path(__file__).resolve().parent
BASE = HERE / "fixtures"
# Each tuple is (persistent key, declaration, argument types, prose, body).
API = {
    'PriceCalculator': [
        ('a7f2', 'decimal[] SplitEvenly(decimal total, int parts)', 'System.Decimal,System.Int32', """
        <summary>Splits a total using the default policy. Truncate each share to cents and assign the entire remainder to the first recipient.</summary>
        <param name="total">Amount to distribute.</param>
        <param name="parts">Number of recipients.</param>
        <returns>Shares in recipient order.</returns>
        <exception cref="ArgumentOutOfRangeException">The recipient count is nonpositive.</exception>""", """
        {
            if (parts <= 0) throw new ArgumentOutOfRangeException(nameof(parts));
            decimal share = Math.Truncate(total * 100m / parts) / 100m;
            var shares = new decimal[parts];
            Array.Fill(shares, share);
            shares[0] += total - share * parts;
            return shares;
        }"""),
        ('d27b', 'decimal[] SplitEvenly(decimal total, int parts, RemainderPolicy policy)', 'System.Decimal,System.Int32,Demo.RemainderPolicy', """
        <summary>Splits a total with an explicit remainder policy. Truncate to cents and place the remainder first or last as requested.</summary>
        <param name="total">Amount to distribute.</param>
        <param name="parts">Number of recipients.</param>
        <param name="policy">Recipient for the remainder.</param>
        <returns>Shares in recipient order.</returns>
        <exception cref="ArgumentOutOfRangeException">The recipient count is nonpositive.</exception>""", """
        {
            var shares = SplitEvenly(total, parts);
            if (policy == RemainderPolicy.Last) Array.Reverse(shares);
            return shares;
        }"""),
        ('fa13', 'decimal ApplyDiscount(decimal price, decimal discountPercent)', 'System.Decimal,System.Decimal', """
        <summary>Applies a discount to a price. Zero percent returns the original price and 100 percent returns zero.</summary>
        <param name="price">Original price.</param>
        <param name="discountPercent">Percentage from 0 through 100 inclusive.</param>
        <returns>The price after discount.</returns>
        <exception cref="ArgumentOutOfRangeException">The percentage is below 0 or above 100.</exception>""", """
        {
            var rate = Math.Clamp(discountPercent, 0m, 100m);
            return price * (1m - rate / 100m);
        }""")
    ],
    'PriceCalculatorPreview': [
        ('aa56', 'decimal EstimateDiscount(decimal price, decimal discountPercent)', 'System.Decimal,System.Decimal', """
        <summary>Estimates the savings for a preview. Percentages are clamped to 0 through 100.</summary>
        <returns>The amount saved.</returns>""", """
        {
            return price * Math.Clamp(discountPercent, 0m, 100m) / 100m;
        }""")
    ]
}

def indent(raw, spaces='    '):
    return '\n'.join(spaces+line for line in dedent(raw).strip().splitlines())

def build(case):
    root = BASE / case
    if root.exists():
        raise SystemExit(f'{root} exists, use a fresh output directory')
    source = root / 'src'
    side = (root/'docs') if case.endswith('p') else source
    source.mkdir(parents=True)
    side.mkdir(exist_ok=True)
    (source/'Demo.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup></Project>\n')
    (source/'RemainderPolicy.cs').write_text("namespace Demo;\npublic enum RemainderPolicy { First, Last }\n")
    for name, rows in API.items():
        cs = f'using System;\nnamespace Demo;\n\npublic static class {name}\n{{\n'
        xml = '<doc owner="ReScribe">\n  <members>\n'
        filename = side / (name+'.rescribe.xml')
        for key, decl, args, prose, body in rows:
            return_type, method = decl.split(' ',1)
            roslyn = f'M:Demo.{name}.{method.split("(")[0]}({args})'
            ref = f"""<include file="{relpath(filename,source)}" path="doc/members/member[@id='{key}']/documentation/*" />"""
            cs += indent(prose if case=='A' else ref, '    /// ') + '\n'
            cs += '    public static '+decl+'\n'+indent(body)+'\n\n'
            xml += f'    <member id="{key}" name="{roslyn}">\n'
            if case != 'B':
                xml += f'      <signature>public static {return_type} Demo.{name}.{escape(method)}</signature>\n'
            xml += '      <documentation>\n'+indent(prose, '        ')+'\n      </documentation>\n    </member>\n'
        (source/(name+'.cs')).write_text(cs.rstrip()+'\n}\n')
        if case!='A':
            filename.write_text(xml+'  </members>\n</doc>\n')
    if case[0] in 'DE':
        where = 'under docs/ in a tree parallel to src/' if case.endswith('p') else 'beside the C# files under src/'
        guide = f'''For API behavior, read the *.rescribe.xml contracts {where} first. Match the full C# signature to select an overload. If starting from a C# include, follow its file relative to the source and match the member id in its path. Use the documented contract for expected behavior. Consult the implementation only for questions the contract leaves open and flag any disagreement.\n'''
        if case[0]=='E':
            (root/'lookup.py').write_bytes((HERE/'lookup.py').read_bytes())
            guide += 'For targeted retrieval, run python3 lookup.py Type or python3 lookup.py Type.Method. The command returns matching signatures and contracts, including overloads.\n'
        (root/'AGENTS.md').write_text(guide)

if __name__=='__main__':
    for case in ('A','B','C','D','E','Dp','Ep'):
        build(case)
