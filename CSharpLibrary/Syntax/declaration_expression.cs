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
	// class associated with syntax rule declaration-expression
	//

	[DataContract]
	public class	declaration_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule declaration-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule declaration-expression
		{
			g_declaration_expression_1 = 1,	// local-variable-type identifier

		};
		#endregion
		#region production markers associated with the syntax rule declaration-expression

		// markers associated with production: declaration-expression -> local-variable-type identifier

		public enum production_marker_1 : ushort
		{
			m_local_variable_type,
			m_identifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule declaration-expression

		// Constructor declaration(s) associated with production(s) of syntax rule declaration-expression

		//
		// Constructor associated with the following production(s)
		// declaration-expression -> local-variable-type identifier

		//

		public declaration_expression (local_variable_type p_local_variable_type, identifier p_identifier) : base ((uint) ProductionID._declaration_expression_ID, (uint) production_kind.g_declaration_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_local_variable_type = p_local_variable_type;
			children[1] = m_identifier = p_identifier;
		}

		public declaration_expression () { }

		// Copy constructor

		public declaration_expression (declaration_expression p_declaration_expression) : base (p_declaration_expression.id, p_declaration_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_declaration_expression.appInfo;
			switch ((production_kind) p_declaration_expression.kind)
			{
				case production_kind.g_declaration_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_local_variable_type = (p_declaration_expression.m_local_variable_type != null) ? new local_variable_type (p_declaration_expression.m_local_variable_type) : null) != null) m_local_variable_type.parent = this;
					if ((children [1] = m_identifier = (p_declaration_expression.m_identifier != null) ? new identifier (p_declaration_expression.m_identifier) : null) != null) m_identifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "declaration_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new declaration_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_local_variable_type?.Dispose ();
			m_identifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule declaration-expression

		// Content changing function(s) associated with production(s) of syntax rule declaration-expression

		//
		// Content changing function associated with following production(s)
		// declaration-expression -> local-variable-type identifier

		//

		public void change(local_variable_type p_local_variable_type, identifier p_identifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_declaration_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_local_variable_type = p_local_variable_type;
			children [1] = m_identifier = p_identifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule declaration-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_local_variable_type != null) && m_local_variable_type.checkInclusion (element) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule declaration-expression

		//
		// emit production tree node associated with any production of syntax rule declaration-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_declaration_expression_1:
					// emit syntax tree node associated with production
					// declaration-expression: local-variable-type identifier

					s += m_local_variable_type.Emit (depth - 1);
					s += " ";
					s += m_identifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule declaration-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "declaration_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_declaration_expression_1:
					// emit syntax tree node associated with production
					// declaration-expression: local-variable-type identifier

					s += m_local_variable_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule declaration-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule declaration-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			declaration_expression.production_kind kind = (declaration_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case declaration_expression.production_kind.g_declaration_expression_1:
					// traverse syntax tree node associated with production
					// declaration-expression: local-variable-type identifier

						m_local_variable_type.Visit (visitor, appData);
						m_identifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_local_variable_type?.reparent (this);
			m_identifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule declaration-expression
		//

		public void _init ()
		{
			m_local_variable_type = null;
			m_identifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule declaration-expression

		// counter of all nodes associated with syntax rule declaration-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule declaration-expression
		[DataMember (Name = "m_local_variable_type")] public local_variable_type m_local_variable_type { get; private set; }
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule declaration-expression

		// delegate function (callback) prototype associated with syntax rule declaration-expression
		public delegate bool declaration_expression_Callback (SyntaxTreeCallbackReason reason, declaration_expression.production_kind kind, declaration_expression p_declaration_expression);

		// event associated with syntax rule declaration-expression
		public event declaration_expression_Callback declaration_expression_Event;

		// event trigger associated with syntax rule declaration-expression
		public bool Raise_declaration_expression_Event (SyntaxTreeCallbackReason reason, declaration_expression.production_kind kind, declaration_expression p_declaration_expression)
		{
			bool? status = declaration_expression_Event?.Invoke (reason, kind, p_declaration_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule declaration-expression
		//
		// traverse syntax tree node associated with any production of syntax rule declaration-expression
		//

		public void Traverse (declaration_expression p_declaration_expression)
		{
			if (p_declaration_expression.isLocked())
				return;
			p_declaration_expression.dolock();
			declaration_expression.production_kind kind = (declaration_expression.production_kind) p_declaration_expression.kind;
			p_declaration_expression.turn_reset ();
			if (Raise_declaration_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_declaration_expression))
			switch (kind)
			{
				case declaration_expression.production_kind.g_declaration_expression_1:
					// traverse syntax tree node associated with production
					// declaration-expression: local-variable-type identifier

					if (Raise_declaration_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_expression))
						Traverse (p_declaration_expression.m_local_variable_type);
					p_declaration_expression.turn_inc ();
					if (Raise_declaration_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_expression))
						Traverse (p_declaration_expression.m_identifier);
					p_declaration_expression.turn_inc ();
					Raise_declaration_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_expression);
				break;
			}
			Raise_declaration_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_declaration_expression);
			p_declaration_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule declaration-expression
		//

		public void TraverseCommon (declaration_expression p_declaration_expression)
		{
			declaration_expression.production_kind kind = (declaration_expression.production_kind) p_declaration_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_declaration_expression))
			switch (kind)
			{
				case declaration_expression.production_kind.g_declaration_expression_1:
					// traverse syntax tree node associated with production
					// declaration-expression: local-variable-type identifier

						TraverseCommon (p_declaration_expression.m_local_variable_type);
						TraverseCommon (p_declaration_expression.m_identifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_declaration_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule declaration-expression

		//
		// create syntax tree node associated with production
		// declaration-expression: local-variable-type identifier

		//

		public declaration_expression declaration_expression_1 (local_variable_type p_local_variable_type, identifier p_identifier)
		{
			declaration_expression p_declaration_expression_ref = new declaration_expression(p_local_variable_type, p_identifier);
			p_local_variable_type.parent = p_declaration_expression_ref;
			p_identifier.parent = p_declaration_expression_ref;
			Raise_declaration_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, declaration_expression.production_kind.g_declaration_expression_1, p_declaration_expression_ref);
			return p_declaration_expression_ref;
		}
		#endregion
	};
}
