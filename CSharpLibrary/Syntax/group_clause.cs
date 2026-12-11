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
	// class associated with syntax rule group-clause
	//

	[DataContract]
	public class	group_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule group-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule group-clause
		{
			g_group_clause_1 = 1,	// group expression by expression

		};
		#endregion
		#region production markers associated with the syntax rule group-clause

		// markers associated with production: group-clause -> group expression by expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			m_expression_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule group-clause

		// Constructor declaration(s) associated with production(s) of syntax rule group-clause

		//
		// Constructor associated with the following production(s)
		// group-clause -> group expression by expression

		//

		public group_clause (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1, expression p_expression_1) : base ((uint) ProductionID._group_clause_ID, (uint) production_kind.g_group_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_group = p_token;
			children[1] = m_expression = p_expression;
			children[2] = m_by = p_token_1;
			children[3] = m_expression_1 = p_expression_1;
		}

		public group_clause () { }

		// Copy constructor

		public group_clause (group_clause p_group_clause) : base (p_group_clause.id, p_group_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_group_clause.appInfo;
			switch ((production_kind) p_group_clause.kind)
			{
				case production_kind.g_group_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_group = (p_group_clause.m_group != null) ? new SyntaxTreeToken (p_group_clause.m_group) : null) != null) m_group.parent = this;
					if ((children [1] = m_expression = (p_group_clause.m_expression != null) ? new expression (p_group_clause.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_by = (p_group_clause.m_by != null) ? new SyntaxTreeToken (p_group_clause.m_by) : null) != null) m_by.parent = this;
					if ((children [3] = m_expression_1 = (p_group_clause.m_expression_1 != null) ? new expression (p_group_clause.m_expression_1) : null) != null) m_expression_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "group_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new group_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_group?.Dispose ();
			m_expression?.Dispose ();
			m_expression_1?.Dispose ();
			m_by?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule group-clause

		// Content changing function(s) associated with production(s) of syntax rule group-clause

		//
		// Content changing function associated with following production(s)
		// group-clause -> group expression by expression

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1, expression p_expression_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_group_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_group = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_by = p_token_1;
			children [3] = m_expression_1 = p_expression_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule group-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_group != null) && m_group.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_expression_1 != null) && m_expression_1.checkInclusion (element) ||
				(m_by != null) && m_by.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule group-clause

		//
		// emit production tree node associated with any production of syntax rule group-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_group_clause_1:
					// emit syntax tree node associated with production
					// group-clause: group expression by expression

					s += m_group.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_by.Emit (depth - 1);
					s += " ";
					s += m_expression_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule group-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "group_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_group_clause_1:
					// emit syntax tree node associated with production
					// group-clause: group expression by expression

					s += "group";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "by";
					s += ' ';
					s += m_expression_1.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule group-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule group-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			group_clause.production_kind kind = (group_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case group_clause.production_kind.g_group_clause_1:
					// traverse syntax tree node associated with production
					// group-clause: group expression by expression

						m_group.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_by.Visit (visitor, appData);
						m_expression_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_group?.reparent (this);
			m_expression?.reparent (this);
			m_expression_1?.reparent (this);

			m_by?.reparent (this);
		}

		//
		// initialize object associated with syntax rule group-clause
		//

		public void _init ()
		{
			m_group = null;
			m_expression = null;
			m_expression_1 = null;
			m_by = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule group-clause

		// counter of all nodes associated with syntax rule group-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule group-clause
		[DataMember (Name = "m_group")] public SyntaxTreeToken m_group { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_expression_1")] public expression m_expression_1 { get; private set; }
		[DataMember (Name = "m_by")] public SyntaxTreeToken m_by { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule group-clause

		// delegate function (callback) prototype associated with syntax rule group-clause
		public delegate bool group_clause_Callback (SyntaxTreeCallbackReason reason, group_clause.production_kind kind, group_clause p_group_clause);

		// event associated with syntax rule group-clause
		public event group_clause_Callback group_clause_Event;

		// event trigger associated with syntax rule group-clause
		public bool Raise_group_clause_Event (SyntaxTreeCallbackReason reason, group_clause.production_kind kind, group_clause p_group_clause)
		{
			bool? status = group_clause_Event?.Invoke (reason, kind, p_group_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule group-clause
		//
		// traverse syntax tree node associated with any production of syntax rule group-clause
		//

		public void Traverse (group_clause p_group_clause)
		{
			if (p_group_clause.isLocked())
				return;
			p_group_clause.dolock();
			group_clause.production_kind kind = (group_clause.production_kind) p_group_clause.kind;
			p_group_clause.turn_reset ();
			if (Raise_group_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_group_clause))
			switch (kind)
			{
				case group_clause.production_kind.g_group_clause_1:
					// traverse syntax tree node associated with production
					// group-clause: group expression by expression

					if (Raise_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_group_clause))
						Traverse (p_group_clause.m_expression);
					p_group_clause.turn_inc ();
					if (Raise_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_group_clause))
						Traverse (p_group_clause.m_expression_1);
					p_group_clause.turn_inc ();
					Raise_group_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_group_clause);
				break;
			}
			Raise_group_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_group_clause);
			p_group_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule group-clause
		//

		public void TraverseCommon (group_clause p_group_clause)
		{
			group_clause.production_kind kind = (group_clause.production_kind) p_group_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_group_clause))
			switch (kind)
			{
				case group_clause.production_kind.g_group_clause_1:
					// traverse syntax tree node associated with production
					// group-clause: group expression by expression

						TraverseCommon (p_group_clause.m_group);
						TraverseCommon (p_group_clause.m_expression);
						TraverseCommon (p_group_clause.m_by);
						TraverseCommon (p_group_clause.m_expression_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_group_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule group-clause

		//
		// create syntax tree node associated with production
		// group-clause: group expression by expression

		//

		public group_clause group_clause_1 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1, expression p_expression_1)
		{
			group_clause p_group_clause_ref = new group_clause(p_token, p_expression, p_token_1, p_expression_1);
			p_token.parent = p_group_clause_ref;
			p_expression.parent = p_group_clause_ref;
			p_token_1.parent = p_group_clause_ref;
			p_expression_1.parent = p_group_clause_ref;
			Raise_group_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, group_clause.production_kind.g_group_clause_1, p_group_clause_ref);
			return p_group_clause_ref;
		}
		#endregion
	};
}
