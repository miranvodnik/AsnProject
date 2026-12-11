//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule query-expression
	//

	[DataContract]
	public class	query_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule query-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule query-expression
		{
			g_query_expression_1 = 1,	// from-clause query-body

		};
		#endregion
		#region production markers associated with the syntax rule query-expression

		// markers associated with production: query-expression -> from-clause query-body

		public enum production_marker_1 : ushort
		{
			m_from_clause,
			m_query_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule query-expression

		// Constructor declaration(s) associated with production(s) of syntax rule query-expression

		//
		// Constructor associated with the following production(s)
		// query-expression -> from-clause query-body

		//

		public query_expression (from_clause p_from_clause, query_body p_query_body) : base ((uint) ProductionID._query_expression_ID, (uint) production_kind.g_query_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_from_clause = p_from_clause;
			children[1] = m_query_body = p_query_body;
		}

		public query_expression () { }

		// Copy constructor

		public query_expression (query_expression p_query_expression) : base (p_query_expression.id, p_query_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_query_expression.appInfo;
			switch ((production_kind) p_query_expression.kind)
			{
				case production_kind.g_query_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_from_clause = (p_query_expression.m_from_clause != null) ? new from_clause (p_query_expression.m_from_clause) : null) != null) m_from_clause.parent = this;
					if ((children [1] = m_query_body = (p_query_expression.m_query_body != null) ? new query_body (p_query_expression.m_query_body) : null) != null) m_query_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "query_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new query_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_from_clause?.Dispose ();
			m_query_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule query-expression

		// Content changing function(s) associated with production(s) of syntax rule query-expression

		//
		// Content changing function associated with following production(s)
		// query-expression -> from-clause query-body

		//

		public void change(from_clause p_from_clause, query_body p_query_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_from_clause = p_from_clause;
			children [1] = m_query_body = p_query_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule query-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_from_clause != null) && m_from_clause.checkInclusion (element) ||
				(m_query_body != null) && m_query_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule query-expression

		//
		// emit production tree node associated with any production of syntax rule query-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_query_expression_1:
					// emit syntax tree node associated with production
					// query-expression: from-clause query-body

					s += m_from_clause.Emit (depth - 1);
					s += " ";
					s += m_query_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule query-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "query_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_query_expression_1:
					// emit syntax tree node associated with production
					// query-expression: from-clause query-body

					s += m_from_clause.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_query_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule query-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule query-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			query_expression.production_kind kind = (query_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case query_expression.production_kind.g_query_expression_1:
					// traverse syntax tree node associated with production
					// query-expression: from-clause query-body

						m_from_clause.Visit (visitor, appData);
						m_query_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_from_clause?.reparent (this);
			m_query_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule query-expression
		//

		public void _init ()
		{
			m_from_clause = null;
			m_query_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule query-expression

		// counter of all nodes associated with syntax rule query-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule query-expression
		[DataMember (Name = "m_from_clause")] public from_clause m_from_clause { get; private set; }
		[DataMember (Name = "m_query_body")] public query_body m_query_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule query-expression

		// delegate function (callback) prototype associated with syntax rule query-expression
		public delegate bool query_expression_Callback (SyntaxTreeCallbackReason reason, query_expression.production_kind kind, query_expression p_query_expression);

		// event associated with syntax rule query-expression
		public event query_expression_Callback query_expression_Event;

		// event trigger associated with syntax rule query-expression
		public bool Raise_query_expression_Event (SyntaxTreeCallbackReason reason, query_expression.production_kind kind, query_expression p_query_expression)
		{
			bool? status = query_expression_Event?.Invoke (reason, kind, p_query_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule query-expression
		//
		// traverse syntax tree node associated with any production of syntax rule query-expression
		//

		public void Traverse (query_expression p_query_expression)
		{
			if (p_query_expression.isLocked())
				return;
			p_query_expression.dolock();
			query_expression.production_kind kind = (query_expression.production_kind) p_query_expression.kind;
			p_query_expression.turn_reset ();
			if (Raise_query_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_query_expression))
			switch (kind)
			{
				case query_expression.production_kind.g_query_expression_1:
					// traverse syntax tree node associated with production
					// query-expression: from-clause query-body

					if (Raise_query_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_expression))
						Traverse (p_query_expression.m_from_clause);
					p_query_expression.turn_inc ();
					if (Raise_query_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_expression))
						Traverse (p_query_expression.m_query_body);
					p_query_expression.turn_inc ();
					Raise_query_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_expression);
				break;
			}
			Raise_query_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_query_expression);
			p_query_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule query-expression
		//

		public void TraverseCommon (query_expression p_query_expression)
		{
			query_expression.production_kind kind = (query_expression.production_kind) p_query_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_query_expression))
			switch (kind)
			{
				case query_expression.production_kind.g_query_expression_1:
					// traverse syntax tree node associated with production
					// query-expression: from-clause query-body

						TraverseCommon (p_query_expression.m_from_clause);
						TraverseCommon (p_query_expression.m_query_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_query_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule query-expression

		//
		// create syntax tree node associated with production
		// query-expression: from-clause query-body

		//

		public query_expression query_expression_1 (from_clause p_from_clause, query_body p_query_body)
		{
			query_expression p_query_expression_ref = new query_expression(p_from_clause, p_query_body);
			p_from_clause.parent = p_query_expression_ref;
			p_query_body.parent = p_query_expression_ref;
			Raise_query_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_expression.production_kind.g_query_expression_1, p_query_expression_ref);
			return p_query_expression_ref;
		}
		#endregion
	};
}
