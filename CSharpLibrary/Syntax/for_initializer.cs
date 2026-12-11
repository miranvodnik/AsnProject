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
	// class associated with syntax rule for-initializer
	//

	[DataContract]
	public class	for_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule for-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule for-initializer
		{
			g_for_initializer_1 = 1,	// local-variable-declaration

			g_for_initializer_2 = 2,	// statement-expression-list

		};
		#endregion
		#region production markers associated with the syntax rule for-initializer

		// markers associated with production: for-initializer -> local-variable-declaration

		public enum production_marker_1 : ushort
		{
			m_local_variable_declaration,
			final
		};

		// markers associated with production: for-initializer -> statement-expression-list

		public enum production_marker_2 : ushort
		{
			m_statement_expression_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule for-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule for-initializer

		//
		// Constructor associated with the following production(s)
		// for-initializer -> local-variable-declaration

		//

		public for_initializer (local_variable_declaration p_local_variable_declaration) : base ((uint) ProductionID._for_initializer_ID, (uint) production_kind.g_for_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_local_variable_declaration = p_local_variable_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// for-initializer -> statement-expression-list

		//

		public for_initializer (statement_expression_list p_statement_expression_list) : base ((uint) ProductionID._for_initializer_ID, (uint) production_kind.g_for_initializer_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_statement_expression_list = p_statement_expression_list;
		}

		public for_initializer () { }

		// Copy constructor

		public for_initializer (for_initializer p_for_initializer) : base (p_for_initializer.id, p_for_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_for_initializer.appInfo;
			switch ((production_kind) p_for_initializer.kind)
			{
				case production_kind.g_for_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_local_variable_declaration = (p_for_initializer.m_local_variable_declaration != null) ? new local_variable_declaration (p_for_initializer.m_local_variable_declaration) : null) != null) m_local_variable_declaration.parent = this;
					break;
				case production_kind.g_for_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_statement_expression_list = (p_for_initializer.m_statement_expression_list != null) ? new statement_expression_list (p_for_initializer.m_statement_expression_list) : null) != null) m_statement_expression_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "for_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new for_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_local_variable_declaration?.Dispose ();
			m_statement_expression_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule for-initializer

		// Content changing function(s) associated with production(s) of syntax rule for-initializer

		//
		// Content changing function associated with following production(s)
		// for-initializer -> local-variable-declaration

		//

		public void change(local_variable_declaration p_local_variable_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_for_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_local_variable_declaration = p_local_variable_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// for-initializer -> statement-expression-list

		//

		public void change(statement_expression_list p_statement_expression_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_for_initializer_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_statement_expression_list = p_statement_expression_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule for-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_local_variable_declaration != null) && m_local_variable_declaration.checkInclusion (element) ||
				(m_statement_expression_list != null) && m_statement_expression_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule for-initializer

		//
		// emit production tree node associated with any production of syntax rule for-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_for_initializer_1:
					// emit syntax tree node associated with production
					// for-initializer: local-variable-declaration

					s += m_local_variable_declaration.Emit (depth - 1);
				break;
				case production_kind.g_for_initializer_2:
					// emit syntax tree node associated with production
					// for-initializer: statement-expression-list

					s += m_statement_expression_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule for-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "for_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_for_initializer_1:
					// emit syntax tree node associated with production
					// for-initializer: local-variable-declaration

					s += m_local_variable_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_for_initializer_2:
					// emit syntax tree node associated with production
					// for-initializer: statement-expression-list

					s += m_statement_expression_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule for-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule for-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			for_initializer.production_kind kind = (for_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case for_initializer.production_kind.g_for_initializer_1:
					// traverse syntax tree node associated with production
					// for-initializer: local-variable-declaration

						m_local_variable_declaration.Visit (visitor, appData);
				break;
				case for_initializer.production_kind.g_for_initializer_2:
					// traverse syntax tree node associated with production
					// for-initializer: statement-expression-list

						m_statement_expression_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_local_variable_declaration?.reparent (this);
			m_statement_expression_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule for-initializer
		//

		public void _init ()
		{
			m_local_variable_declaration = null;
			m_statement_expression_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule for-initializer

		// counter of all nodes associated with syntax rule for-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule for-initializer
		[DataMember (Name = "m_local_variable_declaration")] public local_variable_declaration m_local_variable_declaration { get; private set; }
		[DataMember (Name = "m_statement_expression_list")] public statement_expression_list m_statement_expression_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule for-initializer

		// delegate function (callback) prototype associated with syntax rule for-initializer
		public delegate bool for_initializer_Callback (SyntaxTreeCallbackReason reason, for_initializer.production_kind kind, for_initializer p_for_initializer);

		// event associated with syntax rule for-initializer
		public event for_initializer_Callback for_initializer_Event;

		// event trigger associated with syntax rule for-initializer
		public bool Raise_for_initializer_Event (SyntaxTreeCallbackReason reason, for_initializer.production_kind kind, for_initializer p_for_initializer)
		{
			bool? status = for_initializer_Event?.Invoke (reason, kind, p_for_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule for-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule for-initializer
		//

		public void Traverse (for_initializer p_for_initializer)
		{
			if (p_for_initializer.isLocked())
				return;
			p_for_initializer.dolock();
			for_initializer.production_kind kind = (for_initializer.production_kind) p_for_initializer.kind;
			p_for_initializer.turn_reset ();
			if (Raise_for_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_for_initializer))
			switch (kind)
			{
				case for_initializer.production_kind.g_for_initializer_1:
					// traverse syntax tree node associated with production
					// for-initializer: local-variable-declaration

					if (Raise_for_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_initializer))
						Traverse (p_for_initializer.m_local_variable_declaration);
					p_for_initializer.turn_inc ();
					Raise_for_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_initializer);
				break;
				case for_initializer.production_kind.g_for_initializer_2:
					// traverse syntax tree node associated with production
					// for-initializer: statement-expression-list

					if (Raise_for_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_initializer))
						Traverse (p_for_initializer.m_statement_expression_list);
					p_for_initializer.turn_inc ();
					Raise_for_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_initializer);
				break;
			}
			Raise_for_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_for_initializer);
			p_for_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule for-initializer
		//

		public void TraverseCommon (for_initializer p_for_initializer)
		{
			for_initializer.production_kind kind = (for_initializer.production_kind) p_for_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_for_initializer))
			switch (kind)
			{
				case for_initializer.production_kind.g_for_initializer_1:
					// traverse syntax tree node associated with production
					// for-initializer: local-variable-declaration

						TraverseCommon (p_for_initializer.m_local_variable_declaration);
				break;
				case for_initializer.production_kind.g_for_initializer_2:
					// traverse syntax tree node associated with production
					// for-initializer: statement-expression-list

						TraverseCommon (p_for_initializer.m_statement_expression_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_for_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule for-initializer

		//
		// create syntax tree node associated with production
		// for-initializer: local-variable-declaration

		//

		public for_initializer for_initializer_1 (local_variable_declaration p_local_variable_declaration)
		{
			for_initializer p_for_initializer_ref = new for_initializer(p_local_variable_declaration);
			p_local_variable_declaration.parent = p_for_initializer_ref;
			Raise_for_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_initializer.production_kind.g_for_initializer_1, p_for_initializer_ref);
			return p_for_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// for-initializer: statement-expression-list

		//

		public for_initializer for_initializer_2 (statement_expression_list p_statement_expression_list)
		{
			for_initializer p_for_initializer_ref = new for_initializer(p_statement_expression_list);
			p_statement_expression_list.parent = p_for_initializer_ref;
			Raise_for_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_initializer.production_kind.g_for_initializer_2, p_for_initializer_ref);
			return p_for_initializer_ref;
		}
		#endregion
	};
}
