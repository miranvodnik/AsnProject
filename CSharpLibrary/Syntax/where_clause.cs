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
	// class associated with syntax rule where-clause
	//

	[DataContract]
	public class	where_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule where-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule where-clause
		{
			g_where_clause_1 = 1,	// where boolean-expression

		};
		#endregion
		#region production markers associated with the syntax rule where-clause

		// markers associated with production: where-clause -> where boolean-expression

		public enum production_marker_1 : ushort
		{
			m_boolean_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule where-clause

		// Constructor declaration(s) associated with production(s) of syntax rule where-clause

		//
		// Constructor associated with the following production(s)
		// where-clause -> where boolean-expression

		//

		public where_clause (SyntaxTreeToken p_token, boolean_expression p_boolean_expression) : base ((uint) ProductionID._where_clause_ID, (uint) production_kind.g_where_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_where = p_token;
			children[1] = m_boolean_expression = p_boolean_expression;
		}

		public where_clause () { }

		// Copy constructor

		public where_clause (where_clause p_where_clause) : base (p_where_clause.id, p_where_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_where_clause.appInfo;
			switch ((production_kind) p_where_clause.kind)
			{
				case production_kind.g_where_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_where = (p_where_clause.m_where != null) ? new SyntaxTreeToken (p_where_clause.m_where) : null) != null) m_where.parent = this;
					if ((children [1] = m_boolean_expression = (p_where_clause.m_boolean_expression != null) ? new boolean_expression (p_where_clause.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "where_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new where_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_where?.Dispose ();
			m_boolean_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule where-clause

		// Content changing function(s) associated with production(s) of syntax rule where-clause

		//
		// Content changing function associated with following production(s)
		// where-clause -> where boolean-expression

		//

		public void change(SyntaxTreeToken p_token, boolean_expression p_boolean_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_where_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_where = p_token;
			children [1] = m_boolean_expression = p_boolean_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule where-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_where != null) && m_where.checkInclusion (element) ||
				(m_boolean_expression != null) && m_boolean_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule where-clause

		//
		// emit production tree node associated with any production of syntax rule where-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_where_clause_1:
					// emit syntax tree node associated with production
					// where-clause: where boolean-expression

					s += m_where.Emit (depth - 1);
					s += " ";
					s += m_boolean_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule where-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "where_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_where_clause_1:
					// emit syntax tree node associated with production
					// where-clause: where boolean-expression

					s += "where";
					s += ' ';
					s += m_boolean_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule where-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule where-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			where_clause.production_kind kind = (where_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case where_clause.production_kind.g_where_clause_1:
					// traverse syntax tree node associated with production
					// where-clause: where boolean-expression

						m_where.Visit (visitor, appData);
						m_boolean_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_where?.reparent (this);
			m_boolean_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule where-clause
		//

		public void _init ()
		{
			m_where = null;
			m_boolean_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule where-clause

		// counter of all nodes associated with syntax rule where-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule where-clause
		[DataMember (Name = "m_where")] public SyntaxTreeToken m_where { get; private set; }
		[DataMember (Name = "m_boolean_expression")] public boolean_expression m_boolean_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule where-clause

		// delegate function (callback) prototype associated with syntax rule where-clause
		public delegate bool where_clause_Callback (SyntaxTreeCallbackReason reason, where_clause.production_kind kind, where_clause p_where_clause);

		// event associated with syntax rule where-clause
		public event where_clause_Callback where_clause_Event;

		// event trigger associated with syntax rule where-clause
		public bool Raise_where_clause_Event (SyntaxTreeCallbackReason reason, where_clause.production_kind kind, where_clause p_where_clause)
		{
			bool? status = where_clause_Event?.Invoke (reason, kind, p_where_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule where-clause
		//
		// traverse syntax tree node associated with any production of syntax rule where-clause
		//

		public void Traverse (where_clause p_where_clause)
		{
			if (p_where_clause.isLocked())
				return;
			p_where_clause.dolock();
			where_clause.production_kind kind = (where_clause.production_kind) p_where_clause.kind;
			p_where_clause.turn_reset ();
			if (Raise_where_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_where_clause))
			switch (kind)
			{
				case where_clause.production_kind.g_where_clause_1:
					// traverse syntax tree node associated with production
					// where-clause: where boolean-expression

					if (Raise_where_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_where_clause))
						Traverse (p_where_clause.m_boolean_expression);
					p_where_clause.turn_inc ();
					Raise_where_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_where_clause);
				break;
			}
			Raise_where_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_where_clause);
			p_where_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule where-clause
		//

		public void TraverseCommon (where_clause p_where_clause)
		{
			where_clause.production_kind kind = (where_clause.production_kind) p_where_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_where_clause))
			switch (kind)
			{
				case where_clause.production_kind.g_where_clause_1:
					// traverse syntax tree node associated with production
					// where-clause: where boolean-expression

						TraverseCommon (p_where_clause.m_where);
						TraverseCommon (p_where_clause.m_boolean_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_where_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule where-clause

		//
		// create syntax tree node associated with production
		// where-clause: where boolean-expression

		//

		public where_clause where_clause_1 (SyntaxTreeToken p_token, boolean_expression p_boolean_expression)
		{
			where_clause p_where_clause_ref = new where_clause(p_token, p_boolean_expression);
			p_token.parent = p_where_clause_ref;
			p_boolean_expression.parent = p_where_clause_ref;
			Raise_where_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, where_clause.production_kind.g_where_clause_1, p_where_clause_ref);
			return p_where_clause_ref;
		}
		#endregion
	};
}
