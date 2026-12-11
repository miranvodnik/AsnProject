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
	// class associated with syntax rule select-clause
	//

	[DataContract]
	public class	select_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule select-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule select-clause
		{
			g_select_clause_1 = 1,	// select expression

		};
		#endregion
		#region production markers associated with the syntax rule select-clause

		// markers associated with production: select-clause -> select expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule select-clause

		// Constructor declaration(s) associated with production(s) of syntax rule select-clause

		//
		// Constructor associated with the following production(s)
		// select-clause -> select expression

		//

		public select_clause (SyntaxTreeToken p_token, expression p_expression) : base ((uint) ProductionID._select_clause_ID, (uint) production_kind.g_select_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_select = p_token;
			children[1] = m_expression = p_expression;
		}

		public select_clause () { }

		// Copy constructor

		public select_clause (select_clause p_select_clause) : base (p_select_clause.id, p_select_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_select_clause.appInfo;
			switch ((production_kind) p_select_clause.kind)
			{
				case production_kind.g_select_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_select = (p_select_clause.m_select != null) ? new SyntaxTreeToken (p_select_clause.m_select) : null) != null) m_select.parent = this;
					if ((children [1] = m_expression = (p_select_clause.m_expression != null) ? new expression (p_select_clause.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "select_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new select_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_select?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule select-clause

		// Content changing function(s) associated with production(s) of syntax rule select-clause

		//
		// Content changing function associated with following production(s)
		// select-clause -> select expression

		//

		public void change(SyntaxTreeToken p_token, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_select_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_select = p_token;
			children [1] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule select-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_select != null) && m_select.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule select-clause

		//
		// emit production tree node associated with any production of syntax rule select-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_select_clause_1:
					// emit syntax tree node associated with production
					// select-clause: select expression

					s += m_select.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule select-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "select_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_select_clause_1:
					// emit syntax tree node associated with production
					// select-clause: select expression

					s += "select";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule select-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule select-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			select_clause.production_kind kind = (select_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case select_clause.production_kind.g_select_clause_1:
					// traverse syntax tree node associated with production
					// select-clause: select expression

						m_select.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_select?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule select-clause
		//

		public void _init ()
		{
			m_select = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule select-clause

		// counter of all nodes associated with syntax rule select-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule select-clause
		[DataMember (Name = "m_select")] public SyntaxTreeToken m_select { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule select-clause

		// delegate function (callback) prototype associated with syntax rule select-clause
		public delegate bool select_clause_Callback (SyntaxTreeCallbackReason reason, select_clause.production_kind kind, select_clause p_select_clause);

		// event associated with syntax rule select-clause
		public event select_clause_Callback select_clause_Event;

		// event trigger associated with syntax rule select-clause
		public bool Raise_select_clause_Event (SyntaxTreeCallbackReason reason, select_clause.production_kind kind, select_clause p_select_clause)
		{
			bool? status = select_clause_Event?.Invoke (reason, kind, p_select_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule select-clause
		//
		// traverse syntax tree node associated with any production of syntax rule select-clause
		//

		public void Traverse (select_clause p_select_clause)
		{
			if (p_select_clause.isLocked())
				return;
			p_select_clause.dolock();
			select_clause.production_kind kind = (select_clause.production_kind) p_select_clause.kind;
			p_select_clause.turn_reset ();
			if (Raise_select_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_select_clause))
			switch (kind)
			{
				case select_clause.production_kind.g_select_clause_1:
					// traverse syntax tree node associated with production
					// select-clause: select expression

					if (Raise_select_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_select_clause))
						Traverse (p_select_clause.m_expression);
					p_select_clause.turn_inc ();
					Raise_select_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_select_clause);
				break;
			}
			Raise_select_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_select_clause);
			p_select_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule select-clause
		//

		public void TraverseCommon (select_clause p_select_clause)
		{
			select_clause.production_kind kind = (select_clause.production_kind) p_select_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_select_clause))
			switch (kind)
			{
				case select_clause.production_kind.g_select_clause_1:
					// traverse syntax tree node associated with production
					// select-clause: select expression

						TraverseCommon (p_select_clause.m_select);
						TraverseCommon (p_select_clause.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_select_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule select-clause

		//
		// create syntax tree node associated with production
		// select-clause: select expression

		//

		public select_clause select_clause_1 (SyntaxTreeToken p_token, expression p_expression)
		{
			select_clause p_select_clause_ref = new select_clause(p_token, p_expression);
			p_token.parent = p_select_clause_ref;
			p_expression.parent = p_select_clause_ref;
			Raise_select_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, select_clause.production_kind.g_select_clause_1, p_select_clause_ref);
			return p_select_clause_ref;
		}
		#endregion
	};
}
