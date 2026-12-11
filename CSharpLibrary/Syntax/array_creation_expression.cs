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
	// class associated with syntax rule array-creation-expression
	//

	[DataContract]
	public class	array_creation_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule array-creation-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule array-creation-expression
		{
			g_array_creation_expression_1 = 1,	// new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

			g_array_creation_expression_2 = 2,	// new array-type array-initializer

			g_array_creation_expression_3 = 3,	// new rank-specifier array-initializer

		};
		#endregion
		#region production markers associated with the syntax rule array-creation-expression

		// markers associated with production: array-creation-expression -> new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

		public enum production_marker_1 : ushort
		{
			m_non_array_type,
			m_expression_list,
			m_rank_specifiers_optional,
			m_array_initializer_optional,
			final
		};

		// markers associated with production: array-creation-expression -> new array-type array-initializer

		public enum production_marker_2 : ushort
		{
			m_array_type,
			m_array_initializer,
			final
		};

		// markers associated with production: array-creation-expression -> new rank-specifier array-initializer

		public enum production_marker_3 : ushort
		{
			m_rank_specifier,
			m_array_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule array-creation-expression

		// Constructor declaration(s) associated with production(s) of syntax rule array-creation-expression

		//
		// Constructor associated with the following production(s)
		// array-creation-expression -> new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

		//

		public array_creation_expression (SyntaxTreeToken p_token, non_array_type p_non_array_type, SyntaxTreeToken p_token_1, expression_list p_expression_list, SyntaxTreeToken p_token_2, rank_specifiers_optional p_rank_specifiers_optional, array_initializer_optional p_array_initializer_optional) : base ((uint) ProductionID._array_creation_expression_ID, (uint) production_kind.g_array_creation_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children[0] = m_new = p_token;
			children[1] = m_non_array_type = p_non_array_type;
			children[2] = m_lab = p_token_1;
			children[3] = m_expression_list = p_expression_list;
			children[4] = m_rab = p_token_2;
			children[5] = m_rank_specifiers_optional = p_rank_specifiers_optional;
			children[6] = m_array_initializer_optional = p_array_initializer_optional;
		}

		//
		// Constructor associated with the following production(s)
		// array-creation-expression -> new array-type array-initializer

		//

		public array_creation_expression (SyntaxTreeToken p_token, array_type p_array_type, array_initializer p_array_initializer) : base ((uint) ProductionID._array_creation_expression_ID, (uint) production_kind.g_array_creation_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_new = p_token;
			children[1] = m_array_type = p_array_type;
			children[2] = m_array_initializer = p_array_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// array-creation-expression -> new rank-specifier array-initializer

		//

		public array_creation_expression (SyntaxTreeToken p_token, rank_specifier p_rank_specifier, array_initializer p_array_initializer) : base ((uint) ProductionID._array_creation_expression_ID, (uint) production_kind.g_array_creation_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_new = p_token;
			children[1] = m_rank_specifier = p_rank_specifier;
			children[2] = m_array_initializer = p_array_initializer;
		}

		public array_creation_expression () { }

		// Copy constructor

		public array_creation_expression (array_creation_expression p_array_creation_expression) : base (p_array_creation_expression.id, p_array_creation_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_array_creation_expression.appInfo;
			switch ((production_kind) p_array_creation_expression.kind)
			{
				case production_kind.g_array_creation_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
					if ((children [0] = m_new = (p_array_creation_expression.m_new != null) ? new SyntaxTreeToken (p_array_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_non_array_type = (p_array_creation_expression.m_non_array_type != null) ? new non_array_type (p_array_creation_expression.m_non_array_type) : null) != null) m_non_array_type.parent = this;
					if ((children [2] = m_lab = (p_array_creation_expression.m_lab != null) ? new SyntaxTreeToken (p_array_creation_expression.m_lab) : null) != null) m_lab.parent = this;
					if ((children [3] = m_expression_list = (p_array_creation_expression.m_expression_list != null) ? new expression_list (p_array_creation_expression.m_expression_list) : null) != null) m_expression_list.parent = this;
					if ((children [4] = m_rab = (p_array_creation_expression.m_rab != null) ? new SyntaxTreeToken (p_array_creation_expression.m_rab) : null) != null) m_rab.parent = this;
					if ((children [5] = m_rank_specifiers_optional = (p_array_creation_expression.m_rank_specifiers_optional != null) ? new rank_specifiers_optional (p_array_creation_expression.m_rank_specifiers_optional) : null) != null) m_rank_specifiers_optional.parent = this;
					if ((children [6] = m_array_initializer_optional = (p_array_creation_expression.m_array_initializer_optional != null) ? new array_initializer_optional (p_array_creation_expression.m_array_initializer_optional) : null) != null) m_array_initializer_optional.parent = this;
					break;
				case production_kind.g_array_creation_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_new = (p_array_creation_expression.m_new != null) ? new SyntaxTreeToken (p_array_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_array_type = (p_array_creation_expression.m_array_type != null) ? new array_type (p_array_creation_expression.m_array_type) : null) != null) m_array_type.parent = this;
					if ((children [2] = m_array_initializer = (p_array_creation_expression.m_array_initializer != null) ? new array_initializer (p_array_creation_expression.m_array_initializer) : null) != null) m_array_initializer.parent = this;
					break;
				case production_kind.g_array_creation_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_new = (p_array_creation_expression.m_new != null) ? new SyntaxTreeToken (p_array_creation_expression.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_rank_specifier = (p_array_creation_expression.m_rank_specifier != null) ? new rank_specifier (p_array_creation_expression.m_rank_specifier) : null) != null) m_rank_specifier.parent = this;
					if ((children [2] = m_array_initializer = (p_array_creation_expression.m_array_initializer != null) ? new array_initializer (p_array_creation_expression.m_array_initializer) : null) != null) m_array_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "array_creation_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new array_creation_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_non_array_type?.Dispose ();
			m_lab?.Dispose ();
			m_expression_list?.Dispose ();
			m_rab?.Dispose ();
			m_rank_specifiers_optional?.Dispose ();
			m_array_initializer_optional?.Dispose ();
			m_array_type?.Dispose ();
			m_array_initializer?.Dispose ();
			m_rank_specifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule array-creation-expression

		// Content changing function(s) associated with production(s) of syntax rule array-creation-expression

		//
		// Content changing function associated with following production(s)
		// array-creation-expression -> new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

		//

		public void change(SyntaxTreeToken p_token, non_array_type p_non_array_type, SyntaxTreeToken p_token_1, expression_list p_expression_list, SyntaxTreeToken p_token_2, rank_specifiers_optional p_rank_specifiers_optional, array_initializer_optional p_array_initializer_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_array_creation_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children [0] = m_new = p_token;
			children [1] = m_non_array_type = p_non_array_type;
			children [2] = m_lab = p_token_1;
			children [3] = m_expression_list = p_expression_list;
			children [4] = m_rab = p_token_2;
			children [5] = m_rank_specifiers_optional = p_rank_specifiers_optional;
			children [6] = m_array_initializer_optional = p_array_initializer_optional;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// array-creation-expression -> new array-type array-initializer

		//

		public void change(SyntaxTreeToken p_token, array_type p_array_type, array_initializer p_array_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_array_creation_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_new = p_token;
			children [1] = m_array_type = p_array_type;
			children [2] = m_array_initializer = p_array_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// array-creation-expression -> new rank-specifier array-initializer

		//

		public void change(SyntaxTreeToken p_token, rank_specifier p_rank_specifier, array_initializer p_array_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_array_creation_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_new = p_token;
			children [1] = m_rank_specifier = p_rank_specifier;
			children [2] = m_array_initializer = p_array_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule array-creation-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_non_array_type != null) && m_non_array_type.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_expression_list != null) && m_expression_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				(m_rank_specifiers_optional != null) && m_rank_specifiers_optional.checkInclusion (element) ||
				(m_array_initializer_optional != null) && m_array_initializer_optional.checkInclusion (element) ||
				(m_array_type != null) && m_array_type.checkInclusion (element) ||
				(m_array_initializer != null) && m_array_initializer.checkInclusion (element) ||
				(m_rank_specifier != null) && m_rank_specifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule array-creation-expression

		//
		// emit production tree node associated with any production of syntax rule array-creation-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_array_creation_expression_1:
					// emit syntax tree node associated with production
					// array-creation-expression: new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_non_array_type.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_expression_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
					s += " ";
					s += m_rank_specifiers_optional.Emit (depth - 1);
					s += " ";
					s += m_array_initializer_optional.Emit (depth - 1);
				break;
				case production_kind.g_array_creation_expression_2:
					// emit syntax tree node associated with production
					// array-creation-expression: new array-type array-initializer

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_array_type.Emit (depth - 1);
					s += " ";
					s += m_array_initializer.Emit (depth - 1);
				break;
				case production_kind.g_array_creation_expression_3:
					// emit syntax tree node associated with production
					// array-creation-expression: new rank-specifier array-initializer

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_rank_specifier.Emit (depth - 1);
					s += " ";
					s += m_array_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule array-creation-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "array_creation_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_array_creation_expression_1:
					// emit syntax tree node associated with production
					// array-creation-expression: new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

					s += "new";
					s += ' ';
					s += m_non_array_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_expression_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
					s += ' ';
					s += m_rank_specifiers_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_array_initializer_optional.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_array_creation_expression_2:
					// emit syntax tree node associated with production
					// array-creation-expression: new array-type array-initializer

					s += "new";
					s += ' ';
					s += m_array_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_array_initializer.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_array_creation_expression_3:
					// emit syntax tree node associated with production
					// array-creation-expression: new rank-specifier array-initializer

					s += "new";
					s += ' ';
					s += m_rank_specifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_array_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule array-creation-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule array-creation-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			array_creation_expression.production_kind kind = (array_creation_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case array_creation_expression.production_kind.g_array_creation_expression_1:
					// traverse syntax tree node associated with production
					// array-creation-expression: new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

						m_new.Visit (visitor, appData);
						m_non_array_type.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_expression_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
						m_rank_specifiers_optional.Visit (visitor, appData);
						m_array_initializer_optional.Visit (visitor, appData);
				break;
				case array_creation_expression.production_kind.g_array_creation_expression_2:
					// traverse syntax tree node associated with production
					// array-creation-expression: new array-type array-initializer

						m_new.Visit (visitor, appData);
						m_array_type.Visit (visitor, appData);
						m_array_initializer.Visit (visitor, appData);
				break;
				case array_creation_expression.production_kind.g_array_creation_expression_3:
					// traverse syntax tree node associated with production
					// array-creation-expression: new rank-specifier array-initializer

						m_new.Visit (visitor, appData);
						m_rank_specifier.Visit (visitor, appData);
						m_array_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_non_array_type?.reparent (this);
			m_lab?.reparent (this);
			m_expression_list?.reparent (this);
			m_rab?.reparent (this);
			m_rank_specifiers_optional?.reparent (this);
			m_array_initializer_optional?.reparent (this);
			m_array_type?.reparent (this);
			m_array_initializer?.reparent (this);
			m_rank_specifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule array-creation-expression
		//

		public void _init ()
		{
			m_new = null;
			m_non_array_type = null;
			m_lab = null;
			m_expression_list = null;
			m_rab = null;
			m_rank_specifiers_optional = null;
			m_array_initializer_optional = null;
			m_array_type = null;
			m_array_initializer = null;
			m_rank_specifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule array-creation-expression

		// counter of all nodes associated with syntax rule array-creation-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule array-creation-expression
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_non_array_type")] public non_array_type m_non_array_type { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_expression_list")] public expression_list m_expression_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		[DataMember (Name = "m_rank_specifiers_optional")] public rank_specifiers_optional m_rank_specifiers_optional { get; private set; }
		[DataMember (Name = "m_array_initializer_optional")] public array_initializer_optional m_array_initializer_optional { get; private set; }
		[DataMember (Name = "m_array_type")] public array_type m_array_type { get; private set; }
		[DataMember (Name = "m_array_initializer")] public array_initializer m_array_initializer { get; private set; }
		[DataMember (Name = "m_rank_specifier")] public rank_specifier m_rank_specifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule array-creation-expression

		// delegate function (callback) prototype associated with syntax rule array-creation-expression
		public delegate bool array_creation_expression_Callback (SyntaxTreeCallbackReason reason, array_creation_expression.production_kind kind, array_creation_expression p_array_creation_expression);

		// event associated with syntax rule array-creation-expression
		public event array_creation_expression_Callback array_creation_expression_Event;

		// event trigger associated with syntax rule array-creation-expression
		public bool Raise_array_creation_expression_Event (SyntaxTreeCallbackReason reason, array_creation_expression.production_kind kind, array_creation_expression p_array_creation_expression)
		{
			bool? status = array_creation_expression_Event?.Invoke (reason, kind, p_array_creation_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule array-creation-expression
		//
		// traverse syntax tree node associated with any production of syntax rule array-creation-expression
		//

		public void Traverse (array_creation_expression p_array_creation_expression)
		{
			if (p_array_creation_expression.isLocked())
				return;
			p_array_creation_expression.dolock();
			array_creation_expression.production_kind kind = (array_creation_expression.production_kind) p_array_creation_expression.kind;
			p_array_creation_expression.turn_reset ();
			if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_array_creation_expression))
			switch (kind)
			{
				case array_creation_expression.production_kind.g_array_creation_expression_1:
					// traverse syntax tree node associated with production
					// array-creation-expression: new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_non_array_type);
					p_array_creation_expression.turn_inc ();
					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_expression_list);
					p_array_creation_expression.turn_inc ();
					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_rank_specifiers_optional);
					p_array_creation_expression.turn_inc ();
					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_array_initializer_optional);
					p_array_creation_expression.turn_inc ();
					Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression);
				break;
				case array_creation_expression.production_kind.g_array_creation_expression_2:
					// traverse syntax tree node associated with production
					// array-creation-expression: new array-type array-initializer

					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_array_type);
					p_array_creation_expression.turn_inc ();
					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_array_initializer);
					p_array_creation_expression.turn_inc ();
					Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression);
				break;
				case array_creation_expression.production_kind.g_array_creation_expression_3:
					// traverse syntax tree node associated with production
					// array-creation-expression: new rank-specifier array-initializer

					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_rank_specifier);
					p_array_creation_expression.turn_inc ();
					if (Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression))
						Traverse (p_array_creation_expression.m_array_initializer);
					p_array_creation_expression.turn_inc ();
					Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_array_creation_expression);
				break;
			}
			Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_array_creation_expression);
			p_array_creation_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule array-creation-expression
		//

		public void TraverseCommon (array_creation_expression p_array_creation_expression)
		{
			array_creation_expression.production_kind kind = (array_creation_expression.production_kind) p_array_creation_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_array_creation_expression))
			switch (kind)
			{
				case array_creation_expression.production_kind.g_array_creation_expression_1:
					// traverse syntax tree node associated with production
					// array-creation-expression: new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

						TraverseCommon (p_array_creation_expression.m_new);
						TraverseCommon (p_array_creation_expression.m_non_array_type);
						TraverseCommon (p_array_creation_expression.m_lab);
						TraverseCommon (p_array_creation_expression.m_expression_list);
						TraverseCommon (p_array_creation_expression.m_rab);
						TraverseCommon (p_array_creation_expression.m_rank_specifiers_optional);
						TraverseCommon (p_array_creation_expression.m_array_initializer_optional);
				break;
				case array_creation_expression.production_kind.g_array_creation_expression_2:
					// traverse syntax tree node associated with production
					// array-creation-expression: new array-type array-initializer

						TraverseCommon (p_array_creation_expression.m_new);
						TraverseCommon (p_array_creation_expression.m_array_type);
						TraverseCommon (p_array_creation_expression.m_array_initializer);
				break;
				case array_creation_expression.production_kind.g_array_creation_expression_3:
					// traverse syntax tree node associated with production
					// array-creation-expression: new rank-specifier array-initializer

						TraverseCommon (p_array_creation_expression.m_new);
						TraverseCommon (p_array_creation_expression.m_rank_specifier);
						TraverseCommon (p_array_creation_expression.m_array_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_array_creation_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule array-creation-expression

		//
		// create syntax tree node associated with production
		// array-creation-expression: new non-array-type '[' expression-list ']' rank-specifiers-optional array-initializer-optional

		//

		public array_creation_expression array_creation_expression_1 (SyntaxTreeToken p_token, non_array_type p_non_array_type, SyntaxTreeToken p_token_1, expression_list p_expression_list, SyntaxTreeToken p_token_2, rank_specifiers_optional p_rank_specifiers_optional, array_initializer_optional p_array_initializer_optional)
		{
			array_creation_expression p_array_creation_expression_ref = new array_creation_expression(p_token, p_non_array_type, p_token_1, p_expression_list, p_token_2, p_rank_specifiers_optional, p_array_initializer_optional);
			p_token.parent = p_array_creation_expression_ref;
			p_non_array_type.parent = p_array_creation_expression_ref;
			p_token_1.parent = p_array_creation_expression_ref;
			p_expression_list.parent = p_array_creation_expression_ref;
			p_token_2.parent = p_array_creation_expression_ref;
			p_rank_specifiers_optional.parent = p_array_creation_expression_ref;
			p_array_initializer_optional.parent = p_array_creation_expression_ref;
			Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_creation_expression.production_kind.g_array_creation_expression_1, p_array_creation_expression_ref);
			return p_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// array-creation-expression: new array-type array-initializer

		//

		public array_creation_expression array_creation_expression_2 (SyntaxTreeToken p_token, array_type p_array_type, array_initializer p_array_initializer)
		{
			array_creation_expression p_array_creation_expression_ref = new array_creation_expression(p_token, p_array_type, p_array_initializer);
			p_token.parent = p_array_creation_expression_ref;
			p_array_type.parent = p_array_creation_expression_ref;
			p_array_initializer.parent = p_array_creation_expression_ref;
			Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_creation_expression.production_kind.g_array_creation_expression_2, p_array_creation_expression_ref);
			return p_array_creation_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// array-creation-expression: new rank-specifier array-initializer

		//

		public array_creation_expression array_creation_expression_3 (SyntaxTreeToken p_token, rank_specifier p_rank_specifier, array_initializer p_array_initializer)
		{
			array_creation_expression p_array_creation_expression_ref = new array_creation_expression(p_token, p_rank_specifier, p_array_initializer);
			p_token.parent = p_array_creation_expression_ref;
			p_rank_specifier.parent = p_array_creation_expression_ref;
			p_array_initializer.parent = p_array_creation_expression_ref;
			Raise_array_creation_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, array_creation_expression.production_kind.g_array_creation_expression_3, p_array_creation_expression_ref);
			return p_array_creation_expression_ref;
		}
		#endregion
	};
}
