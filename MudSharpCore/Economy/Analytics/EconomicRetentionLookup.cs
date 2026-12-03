#nullable enable

using System.Linq.Expressions;

namespace MudSharp.Economy.Analytics;

internal static class EconomicRetentionLookup
{
	// Keep each indexed composite-key lookup small, even if every receipt belongs to a different series.
	internal static IEnumerable<T> Load<T, TKey>(IQueryable<T> table, IEnumerable<TKey> keys,
		Func<TKey, Expression<Func<T, bool>>> predicate)
	{
		foreach (var chunk in keys.Chunk(32))
		{
			Expression<Func<T, bool>> match = _ => false;
			foreach (var key in chunk) match = Or(match, predicate(key));
			foreach (var row in table.Where(match).ToList()) yield return row;
		}
	}

	private static Expression<Func<T, bool>> Or<T>(Expression<Func<T, bool>> left,
		Expression<Func<T, bool>> right)
	{
		var parameter = left.Parameters[0];
		var rightBody = new ReplaceParameterVisitor(right.Parameters[0], parameter).Visit(right.Body)!;
		return Expression.Lambda<Func<T, bool>>(Expression.OrElse(left.Body, rightBody), parameter);
	}

	private sealed class ReplaceParameterVisitor(ParameterExpression source, ParameterExpression destination)
		: ExpressionVisitor
	{
		protected override Expression VisitParameter(ParameterExpression node) =>
			node == source ? destination : base.VisitParameter(node);
	}

}
