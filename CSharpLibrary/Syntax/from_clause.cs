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
	// class associated with syntax rule from-clause
	//

	[DataContract]
	public class	from_clause : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule from-clause
		public enum production_kind : ushort	// enumerated production(s) of syntax rule from-clause
		{
			g_from_clause_1 = 1,	// from type-optional identifier in expression

		};
		#endregion
		#region production markers associated with the syntax rule from-clause

		// markers associated with production: from-clause -> from type-optional identifier in expression

		public enum production_marker_1 : ushort
		{
			m_type_optional,
			m_identifier,
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule from-clause

		// Constructor declaration(s) associated with production(s) of syntax rule from-clause

		//
		// Constructor associated with the following production(s)
		// from-clause -> from type-optional identifier in expression

		//

		public from_clause (SyntaxTreeToken p_token, type_optional p_type_optional, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression) : base ((uint) ProductionID._from_clause_ID, (uint) production_kind.g_from_clause_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_from = p_token;
			children[1] = m_type_optional = p_type_optional;
			children[2] = m_identifier = p_identifier;
			children[3] = m_in = p_token_1;
			children[4] = m_expression = p_expression;
		}

		public from_clause () { }

		// Copy constructor

		public from_clause (from_clause p_from_clause) : base (p_from_clause.id, p_from_clause.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_from_clause.appInfo;
			switch ((production_kind) p_from_clause.kind)
			{
				case production_kind.g_from_clause_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_from = (p_from_clause.m_from != null) ? new SyntaxTreeToken (p_from_clause.m_from) : null) != null) m_from.parent = this;
					if ((children [1] = m_type_optional = (p_from_clause.m_type_optional != null) ? new type_optional (p_from_clause.m_type_optional) : null) != null) m_type_optional.parent = this;
					if ((children [2] = m_identifier = (p_from_clause.m_identifier != null) ? new identifier (p_from_clause.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [3] = m_in = (p_from_clause.m_in != null) ? new SyntaxTreeToken (p_from_clause.m_in) : null) != null) m_in.parent = this;
					if ((children [4] = m_expression = (p_from_clause.m_expression != null) ? new expression (p_from_clause.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "from_clause" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new from_clause (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_from?.Dispose ();
			m_type_optional?.Dispose ();
			m_identifier?.Dispose ();
			m_in?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule from-clause

		// Content changing function(s) associated with production(s) of syntax rule from-clause

		//
		// Content changing function associated with following production(s)
		// from-clause -> from type-optional identifier in expression

		//

		public void change(SyntaxTreeToken p_token, type_optional p_type_optional, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_from_clause_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_from = p_token;
			children [1] = m_type_optional = p_type_optional;
			children [2] = m_identifier = p_identifier;
			children [3] = m_in = p_token_1;
			children [4] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule from-clause
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_from != null) && m_from.checkInclusion (element) ||
				(m_type_optional != null) && m_type_optional.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule from-clause

		//
		// emit production tree node associated with any production of syntax rule from-clause
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_from_clause_1:
					// emit syntax tree node associated with production
					// from-clause: from type-optional identifier in expression

					s += m_from.Emit (depth - 1);
					s += " ";
					s += m_type_optional.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_in.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule from-clause
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "from_clause (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_from_clause_1:
					// emit syntax tree node associated with production
					// from-clause: from type-optional identifier in expression

					s += "from";
					s += ' ';
					s += m_type_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "in";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule from-clause

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule from-clause with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			from_clause.production_kind kind = (from_clause.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case from_clause.production_kind.g_from_clause_1:
					// traverse syntax tree node associated with production
					// from-clause: from type-optional identifier in expression

						m_from.Visit (visitor, appData);
						m_type_optional.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
						m_in.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_from?.reparent (this);
			m_type_optional?.reparent (this);
			m_identifier?.reparent (this);
			m_in?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule from-clause
		//

		public void _init ()
		{
			m_from = null;
			m_type_optional = null;
			m_identifier = null;
			m_in = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule from-clause

		// counter of all nodes associated with syntax rule from-clause
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule from-clause
		[DataMember (Name = "m_from")] public SyntaxTreeToken m_from { get; private set; }
		[DataMember (Name = "m_type_optional")] public type_optional m_type_optional { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule from-clause

		// delegate function (callback) prototype associated with syntax rule from-clause
		public delegate bool from_clause_Callback (SyntaxTreeCallbackReason reason, from_clause.production_kind kind, from_clause p_from_clause);

		// event associated with syntax rule from-clause
		public event from_clause_Callback from_clause_Event;

		// event trigger associated with syntax rule from-clause
		public bool Raise_from_clause_Event (SyntaxTreeCallbackReason reason, from_clause.production_kind kind, from_clause p_from_clause)
		{
			bool? status = from_clause_Event?.Invoke (reason, kind, p_from_clause);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule from-clause
		//
		// traverse syntax tree node associated with any production of syntax rule from-clause
		//

		public void Traverse (from_clause p_from_clause)
		{
			if (p_from_clause.isLocked())
				return;
			p_from_clause.dolock();
			from_clause.production_kind kind = (from_clause.production_kind) p_from_clause.kind;
			p_from_clause.turn_reset ();
			if (Raise_from_clause_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_from_clause))
			switch (kind)
			{
				case from_clause.production_kind.g_from_clause_1:
					// traverse syntax tree node associated with production
					// from-clause: from type-optional identifier in expression

					if (Raise_from_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_from_clause))
						Traverse (p_from_clause.m_type_optional);
					p_from_clause.turn_inc ();
					if (Raise_from_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_from_clause))
						Traverse (p_from_clause.m_identifier);
					p_from_clause.turn_inc ();
					if (Raise_from_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_from_clause))
						Traverse (p_from_clause.m_expression);
					p_from_clause.turn_inc ();
					Raise_from_clause_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_from_clause);
				break;
			}
			Raise_from_clause_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_from_clause);
			p_from_clause.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule from-clause
		//

		public void TraverseCommon (from_clause p_from_clause)
		{
			from_clause.production_kind kind = (from_clause.production_kind) p_from_clause.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_from_clause))
			switch (kind)
			{
				case from_clause.production_kind.g_from_clause_1:
					// traverse syntax tree node associated with production
					// from-clause: from type-optional identifier in expression

						TraverseCommon (p_from_clause.m_from);
						TraverseCommon (p_from_clause.m_type_optional);
						TraverseCommon (p_from_clause.m_identifier);
						TraverseCommon (p_from_clause.m_in);
						TraverseCommon (p_from_clause.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_from_clause);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule from-clause

		//
		// create syntax tree node associated with production
		// from-clause: from type-optional identifier in expression

		//

		public from_clause from_clause_1 (SyntaxTreeToken p_token, type_optional p_type_optional, identifier p_identifier, SyntaxTreeToken p_token_1, expression p_expression)
		{
			from_clause p_from_clause_ref = new from_clause(p_token, p_type_optional, p_identifier, p_token_1, p_expression);
			p_token.parent = p_from_clause_ref;
			p_type_optional.parent = p_from_clause_ref;
			p_identifier.parent = p_from_clause_ref;
			p_token_1.parent = p_from_clause_ref;
			p_expression.parent = p_from_clause_ref;
			Raise_from_clause_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, from_clause.production_kind.g_from_clause_1, p_from_clause_ref);
			return p_from_clause_ref;
		}
		#endregion
	};
}
