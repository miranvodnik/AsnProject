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
	// class associated with syntax rule query-body
	//

	[DataContract]
	public class	query_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule query-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule query-body
		{
			g_query_body_1 = 1,	// query-body-clauses-optional select-or-group-clause query-continuation-optional

		};
		#endregion
		#region production markers associated with the syntax rule query-body

		// markers associated with production: query-body -> query-body-clauses-optional select-or-group-clause query-continuation-optional

		public enum production_marker_1 : ushort
		{
			m_query_body_clauses_optional,
			m_select_or_group_clause,
			m_query_continuation_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule query-body

		// Constructor declaration(s) associated with production(s) of syntax rule query-body

		//
		// Constructor associated with the following production(s)
		// query-body -> query-body-clauses-optional select-or-group-clause query-continuation-optional

		//

		public query_body (query_body_clauses_optional p_query_body_clauses_optional, select_or_group_clause p_select_or_group_clause, query_continuation_optional p_query_continuation_optional) : base ((uint) ProductionID._query_body_ID, (uint) production_kind.g_query_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_query_body_clauses_optional = p_query_body_clauses_optional;
			children[1] = m_select_or_group_clause = p_select_or_group_clause;
			children[2] = m_query_continuation_optional = p_query_continuation_optional;
		}

		public query_body () { }

		// Copy constructor

		public query_body (query_body p_query_body) : base (p_query_body.id, p_query_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_query_body.appInfo;
			switch ((production_kind) p_query_body.kind)
			{
				case production_kind.g_query_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_query_body_clauses_optional = (p_query_body.m_query_body_clauses_optional != null) ? new query_body_clauses_optional (p_query_body.m_query_body_clauses_optional) : null) != null) m_query_body_clauses_optional.parent = this;
					if ((children [1] = m_select_or_group_clause = (p_query_body.m_select_or_group_clause != null) ? new select_or_group_clause (p_query_body.m_select_or_group_clause) : null) != null) m_select_or_group_clause.parent = this;
					if ((children [2] = m_query_continuation_optional = (p_query_body.m_query_continuation_optional != null) ? new query_continuation_optional (p_query_body.m_query_continuation_optional) : null) != null) m_query_continuation_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "query_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new query_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_query_body_clauses_optional?.Dispose ();
			m_select_or_group_clause?.Dispose ();
			m_query_continuation_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule query-body

		// Content changing function(s) associated with production(s) of syntax rule query-body

		//
		// Content changing function associated with following production(s)
		// query-body -> query-body-clauses-optional select-or-group-clause query-continuation-optional

		//

		public void change(query_body_clauses_optional p_query_body_clauses_optional, select_or_group_clause p_select_or_group_clause, query_continuation_optional p_query_continuation_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_query_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_query_body_clauses_optional = p_query_body_clauses_optional;
			children [1] = m_select_or_group_clause = p_select_or_group_clause;
			children [2] = m_query_continuation_optional = p_query_continuation_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule query-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_query_body_clauses_optional != null) && m_query_body_clauses_optional.checkInclusion (element) ||
				(m_select_or_group_clause != null) && m_select_or_group_clause.checkInclusion (element) ||
				(m_query_continuation_optional != null) && m_query_continuation_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule query-body

		//
		// emit production tree node associated with any production of syntax rule query-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_query_body_1:
					// emit syntax tree node associated with production
					// query-body: query-body-clauses-optional select-or-group-clause query-continuation-optional

					s += m_query_body_clauses_optional.Emit (depth - 1);
					s += " ";
					s += m_select_or_group_clause.Emit (depth - 1);
					s += " ";
					s += m_query_continuation_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule query-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "query_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_query_body_1:
					// emit syntax tree node associated with production
					// query-body: query-body-clauses-optional select-or-group-clause query-continuation-optional

					s += m_query_body_clauses_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_select_or_group_clause.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_query_continuation_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule query-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule query-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			query_body.production_kind kind = (query_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case query_body.production_kind.g_query_body_1:
					// traverse syntax tree node associated with production
					// query-body: query-body-clauses-optional select-or-group-clause query-continuation-optional

						m_query_body_clauses_optional.Visit (visitor, appData);
						m_select_or_group_clause.Visit (visitor, appData);
						m_query_continuation_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_query_body_clauses_optional?.reparent (this);
			m_select_or_group_clause?.reparent (this);
			m_query_continuation_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule query-body
		//

		public void _init ()
		{
			m_query_body_clauses_optional = null;
			m_select_or_group_clause = null;
			m_query_continuation_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule query-body

		// counter of all nodes associated with syntax rule query-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule query-body
		[DataMember (Name = "m_query_body_clauses_optional")] public query_body_clauses_optional m_query_body_clauses_optional { get; private set; }
		[DataMember (Name = "m_select_or_group_clause")] public select_or_group_clause m_select_or_group_clause { get; private set; }
		[DataMember (Name = "m_query_continuation_optional")] public query_continuation_optional m_query_continuation_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule query-body

		// delegate function (callback) prototype associated with syntax rule query-body
		public delegate bool query_body_Callback (SyntaxTreeCallbackReason reason, query_body.production_kind kind, query_body p_query_body);

		// event associated with syntax rule query-body
		public event query_body_Callback query_body_Event;

		// event trigger associated with syntax rule query-body
		public bool Raise_query_body_Event (SyntaxTreeCallbackReason reason, query_body.production_kind kind, query_body p_query_body)
		{
			bool? status = query_body_Event?.Invoke (reason, kind, p_query_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule query-body
		//
		// traverse syntax tree node associated with any production of syntax rule query-body
		//

		public void Traverse (query_body p_query_body)
		{
			if (p_query_body.isLocked())
				return;
			p_query_body.dolock();
			query_body.production_kind kind = (query_body.production_kind) p_query_body.kind;
			p_query_body.turn_reset ();
			if (Raise_query_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_query_body))
			switch (kind)
			{
				case query_body.production_kind.g_query_body_1:
					// traverse syntax tree node associated with production
					// query-body: query-body-clauses-optional select-or-group-clause query-continuation-optional

					if (Raise_query_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body))
						Traverse (p_query_body.m_query_body_clauses_optional);
					p_query_body.turn_inc ();
					if (Raise_query_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body))
						Traverse (p_query_body.m_select_or_group_clause);
					p_query_body.turn_inc ();
					if (Raise_query_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body))
						Traverse (p_query_body.m_query_continuation_optional);
					p_query_body.turn_inc ();
					Raise_query_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_query_body);
				break;
			}
			Raise_query_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_query_body);
			p_query_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule query-body
		//

		public void TraverseCommon (query_body p_query_body)
		{
			query_body.production_kind kind = (query_body.production_kind) p_query_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_query_body))
			switch (kind)
			{
				case query_body.production_kind.g_query_body_1:
					// traverse syntax tree node associated with production
					// query-body: query-body-clauses-optional select-or-group-clause query-continuation-optional

						TraverseCommon (p_query_body.m_query_body_clauses_optional);
						TraverseCommon (p_query_body.m_select_or_group_clause);
						TraverseCommon (p_query_body.m_query_continuation_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_query_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule query-body

		//
		// create syntax tree node associated with production
		// query-body: query-body-clauses-optional select-or-group-clause query-continuation-optional

		//

		public query_body query_body_1 (query_body_clauses_optional p_query_body_clauses_optional, select_or_group_clause p_select_or_group_clause, query_continuation_optional p_query_continuation_optional)
		{
			query_body p_query_body_ref = new query_body(p_query_body_clauses_optional, p_select_or_group_clause, p_query_continuation_optional);
			p_query_body_clauses_optional.parent = p_query_body_ref;
			p_select_or_group_clause.parent = p_query_body_ref;
			p_query_continuation_optional.parent = p_query_body_ref;
			Raise_query_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, query_body.production_kind.g_query_body_1, p_query_body_ref);
			return p_query_body_ref;
		}
		#endregion
	};
}
