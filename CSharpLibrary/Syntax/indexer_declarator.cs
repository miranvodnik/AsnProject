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
	// class associated with syntax rule indexer-declarator
	//

	[DataContract]
	public class	indexer_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule indexer-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule indexer-declarator
		{
			g_indexer_declarator_1 = 1,	// ref-readonly-optional type this '[' formal-parameter-list ']'

			g_indexer_declarator_2 = 2,	// ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

		};
		#endregion
		#region production markers associated with the syntax rule indexer-declarator

		// markers associated with production: indexer-declarator -> ref-readonly-optional type this '[' formal-parameter-list ']'

		public enum production_marker_1 : ushort
		{
			m_ref_readonly_optional,
			m_type,
			m_formal_parameter_list,
			final
		};

		// markers associated with production: indexer-declarator -> ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

		public enum production_marker_2 : ushort
		{
			m_ref_readonly_optional,
			m_type,
			m_interface_type,
			m_formal_parameter_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule indexer-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule indexer-declarator

		//
		// Constructor associated with the following production(s)
		// indexer-declarator -> ref-readonly-optional type this '[' formal-parameter-list ']'

		//

		public indexer_declarator (ref_readonly_optional p_ref_readonly_optional, type p_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._indexer_declarator_ID, (uint) production_kind.g_indexer_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children[0] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[1] = m_type = p_type;
			children[2] = m_this = p_token;
			children[3] = m_lab = p_token_1;
			children[4] = m_formal_parameter_list = p_formal_parameter_list;
			children[5] = m_rab = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// indexer-declarator -> ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

		//

		public indexer_declarator (ref_readonly_optional p_ref_readonly_optional, type p_type, interface_type p_interface_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_3) : base ((uint) ProductionID._indexer_declarator_ID, (uint) production_kind.g_indexer_declarator_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children[0] = m_ref_readonly_optional = p_ref_readonly_optional;
			children[1] = m_type = p_type;
			children[2] = m_interface_type = p_interface_type;
			children[3] = m_dot = p_token;
			children[4] = m_this = p_token_1;
			children[5] = m_lab = p_token_2;
			children[6] = m_formal_parameter_list = p_formal_parameter_list;
			children[7] = m_rab = p_token_3;
		}

		public indexer_declarator () { }

		// Copy constructor

		public indexer_declarator (indexer_declarator p_indexer_declarator) : base (p_indexer_declarator.id, p_indexer_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_indexer_declarator.appInfo;
			switch ((production_kind) p_indexer_declarator.kind)
			{
				case production_kind.g_indexer_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_ref_readonly_optional = (p_indexer_declarator.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_indexer_declarator.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [1] = m_type = (p_indexer_declarator.m_type != null) ? new type (p_indexer_declarator.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_this = (p_indexer_declarator.m_this != null) ? new SyntaxTreeToken (p_indexer_declarator.m_this) : null) != null) m_this.parent = this;
					if ((children [3] = m_lab = (p_indexer_declarator.m_lab != null) ? new SyntaxTreeToken (p_indexer_declarator.m_lab) : null) != null) m_lab.parent = this;
					if ((children [4] = m_formal_parameter_list = (p_indexer_declarator.m_formal_parameter_list != null) ? new formal_parameter_list (p_indexer_declarator.m_formal_parameter_list) : null) != null) m_formal_parameter_list.parent = this;
					if ((children [5] = m_rab = (p_indexer_declarator.m_rab != null) ? new SyntaxTreeToken (p_indexer_declarator.m_rab) : null) != null) m_rab.parent = this;
					break;
				case production_kind.g_indexer_declarator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
					if ((children [0] = m_ref_readonly_optional = (p_indexer_declarator.m_ref_readonly_optional != null) ? new ref_readonly_optional (p_indexer_declarator.m_ref_readonly_optional) : null) != null) m_ref_readonly_optional.parent = this;
					if ((children [1] = m_type = (p_indexer_declarator.m_type != null) ? new type (p_indexer_declarator.m_type) : null) != null) m_type.parent = this;
					if ((children [2] = m_interface_type = (p_indexer_declarator.m_interface_type != null) ? new interface_type (p_indexer_declarator.m_interface_type) : null) != null) m_interface_type.parent = this;
					if ((children [3] = m_dot = (p_indexer_declarator.m_dot != null) ? new SyntaxTreeToken (p_indexer_declarator.m_dot) : null) != null) m_dot.parent = this;
					if ((children [4] = m_this = (p_indexer_declarator.m_this != null) ? new SyntaxTreeToken (p_indexer_declarator.m_this) : null) != null) m_this.parent = this;
					if ((children [5] = m_lab = (p_indexer_declarator.m_lab != null) ? new SyntaxTreeToken (p_indexer_declarator.m_lab) : null) != null) m_lab.parent = this;
					if ((children [6] = m_formal_parameter_list = (p_indexer_declarator.m_formal_parameter_list != null) ? new formal_parameter_list (p_indexer_declarator.m_formal_parameter_list) : null) != null) m_formal_parameter_list.parent = this;
					if ((children [7] = m_rab = (p_indexer_declarator.m_rab != null) ? new SyntaxTreeToken (p_indexer_declarator.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "indexer_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new indexer_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref_readonly_optional?.Dispose ();
			m_type?.Dispose ();
			m_this?.Dispose ();
			m_lab?.Dispose ();
			m_formal_parameter_list?.Dispose ();
			m_rab?.Dispose ();
			m_interface_type?.Dispose ();
			m_dot?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule indexer-declarator

		// Content changing function(s) associated with production(s) of syntax rule indexer-declarator

		//
		// Content changing function associated with following production(s)
		// indexer-declarator -> ref-readonly-optional type this '[' formal-parameter-list ']'

		//

		public void change(ref_readonly_optional p_ref_readonly_optional, type p_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
			children [0] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [1] = m_type = p_type;
			children [2] = m_this = p_token;
			children [3] = m_lab = p_token_1;
			children [4] = m_formal_parameter_list = p_formal_parameter_list;
			children [5] = m_rab = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// indexer-declarator -> ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

		//

		public void change(ref_readonly_optional p_ref_readonly_optional, type p_type, interface_type p_interface_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_3)
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_declarator_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 8);
			children [0] = m_ref_readonly_optional = p_ref_readonly_optional;
			children [1] = m_type = p_type;
			children [2] = m_interface_type = p_interface_type;
			children [3] = m_dot = p_token;
			children [4] = m_this = p_token_1;
			children [5] = m_lab = p_token_2;
			children [6] = m_formal_parameter_list = p_formal_parameter_list;
			children [7] = m_rab = p_token_3;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule indexer-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref_readonly_optional != null) && m_ref_readonly_optional.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_this != null) && m_this.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_formal_parameter_list != null) && m_formal_parameter_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				(m_interface_type != null) && m_interface_type.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule indexer-declarator

		//
		// emit production tree node associated with any production of syntax rule indexer-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_indexer_declarator_1:
					// emit syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type this '[' formal-parameter-list ']'

					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_this.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_formal_parameter_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
				case production_kind.g_indexer_declarator_2:
					// emit syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

					s += m_ref_readonly_optional.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_interface_type.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_this.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_formal_parameter_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule indexer-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "indexer_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_indexer_declarator_1:
					// emit syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type this '[' formal-parameter-list ']'

					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "this";
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_formal_parameter_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
				case production_kind.g_indexer_declarator_2:
					// emit syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

					s += m_ref_readonly_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_interface_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "dot";
					s += ' ';
					s += "this";
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_formal_parameter_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule indexer-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			indexer_declarator.production_kind kind = (indexer_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case indexer_declarator.production_kind.g_indexer_declarator_1:
					// traverse syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type this '[' formal-parameter-list ']'

						m_ref_readonly_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_this.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_formal_parameter_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
				case indexer_declarator.production_kind.g_indexer_declarator_2:
					// traverse syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

						m_ref_readonly_optional.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_interface_type.Visit (visitor, appData);
						m_dot.Visit (visitor, appData);
						m_this.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_formal_parameter_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref_readonly_optional?.reparent (this);
			m_type?.reparent (this);
			m_this?.reparent (this);
			m_lab?.reparent (this);
			m_formal_parameter_list?.reparent (this);
			m_rab?.reparent (this);
			m_interface_type?.reparent (this);
			m_dot?.reparent (this);
		}

		//
		// initialize object associated with syntax rule indexer-declarator
		//

		public void _init ()
		{
			m_ref_readonly_optional = null;
			m_type = null;
			m_this = null;
			m_lab = null;
			m_formal_parameter_list = null;
			m_rab = null;
			m_interface_type = null;
			m_dot = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule indexer-declarator

		// counter of all nodes associated with syntax rule indexer-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule indexer-declarator
		[DataMember (Name = "m_ref_readonly_optional")] public ref_readonly_optional m_ref_readonly_optional { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_this")] public SyntaxTreeToken m_this { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_formal_parameter_list")] public formal_parameter_list m_formal_parameter_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		[DataMember (Name = "m_interface_type")] public interface_type m_interface_type { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule indexer-declarator

		// delegate function (callback) prototype associated with syntax rule indexer-declarator
		public delegate bool indexer_declarator_Callback (SyntaxTreeCallbackReason reason, indexer_declarator.production_kind kind, indexer_declarator p_indexer_declarator);

		// event associated with syntax rule indexer-declarator
		public event indexer_declarator_Callback indexer_declarator_Event;

		// event trigger associated with syntax rule indexer-declarator
		public bool Raise_indexer_declarator_Event (SyntaxTreeCallbackReason reason, indexer_declarator.production_kind kind, indexer_declarator p_indexer_declarator)
		{
			bool? status = indexer_declarator_Event?.Invoke (reason, kind, p_indexer_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule indexer-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule indexer-declarator
		//

		public void Traverse (indexer_declarator p_indexer_declarator)
		{
			if (p_indexer_declarator.isLocked())
				return;
			p_indexer_declarator.dolock();
			indexer_declarator.production_kind kind = (indexer_declarator.production_kind) p_indexer_declarator.kind;
			p_indexer_declarator.turn_reset ();
			if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_indexer_declarator))
			switch (kind)
			{
				case indexer_declarator.production_kind.g_indexer_declarator_1:
					// traverse syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type this '[' formal-parameter-list ']'

					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_ref_readonly_optional);
					p_indexer_declarator.turn_inc ();
					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_type);
					p_indexer_declarator.turn_inc ();
					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_formal_parameter_list);
					p_indexer_declarator.turn_inc ();
					Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator);
				break;
				case indexer_declarator.production_kind.g_indexer_declarator_2:
					// traverse syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_ref_readonly_optional);
					p_indexer_declarator.turn_inc ();
					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_type);
					p_indexer_declarator.turn_inc ();
					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_interface_type);
					p_indexer_declarator.turn_inc ();
					if (Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator))
						Traverse (p_indexer_declarator.m_formal_parameter_list);
					p_indexer_declarator.turn_inc ();
					Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_declarator);
				break;
			}
			Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_indexer_declarator);
			p_indexer_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-declarator
		//

		public void TraverseCommon (indexer_declarator p_indexer_declarator)
		{
			indexer_declarator.production_kind kind = (indexer_declarator.production_kind) p_indexer_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_indexer_declarator))
			switch (kind)
			{
				case indexer_declarator.production_kind.g_indexer_declarator_1:
					// traverse syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type this '[' formal-parameter-list ']'

						TraverseCommon (p_indexer_declarator.m_ref_readonly_optional);
						TraverseCommon (p_indexer_declarator.m_type);
						TraverseCommon (p_indexer_declarator.m_this);
						TraverseCommon (p_indexer_declarator.m_lab);
						TraverseCommon (p_indexer_declarator.m_formal_parameter_list);
						TraverseCommon (p_indexer_declarator.m_rab);
				break;
				case indexer_declarator.production_kind.g_indexer_declarator_2:
					// traverse syntax tree node associated with production
					// indexer-declarator: ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

						TraverseCommon (p_indexer_declarator.m_ref_readonly_optional);
						TraverseCommon (p_indexer_declarator.m_type);
						TraverseCommon (p_indexer_declarator.m_interface_type);
						TraverseCommon (p_indexer_declarator.m_dot);
						TraverseCommon (p_indexer_declarator.m_this);
						TraverseCommon (p_indexer_declarator.m_lab);
						TraverseCommon (p_indexer_declarator.m_formal_parameter_list);
						TraverseCommon (p_indexer_declarator.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_indexer_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule indexer-declarator

		//
		// create syntax tree node associated with production
		// indexer-declarator: ref-readonly-optional type this '[' formal-parameter-list ']'

		//

		public indexer_declarator indexer_declarator_1 (ref_readonly_optional p_ref_readonly_optional, type p_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_2)
		{
			indexer_declarator p_indexer_declarator_ref = new indexer_declarator(p_ref_readonly_optional, p_type, p_token, p_token_1, p_formal_parameter_list, p_token_2);
			p_ref_readonly_optional.parent = p_indexer_declarator_ref;
			p_type.parent = p_indexer_declarator_ref;
			p_token.parent = p_indexer_declarator_ref;
			p_token_1.parent = p_indexer_declarator_ref;
			p_formal_parameter_list.parent = p_indexer_declarator_ref;
			p_token_2.parent = p_indexer_declarator_ref;
			Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_declarator.production_kind.g_indexer_declarator_1, p_indexer_declarator_ref);
			return p_indexer_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// indexer-declarator: ref-readonly-optional type interface-type '.' this '[' formal-parameter-list ']'

		//

		public indexer_declarator indexer_declarator_2 (ref_readonly_optional p_ref_readonly_optional, type p_type, interface_type p_interface_type, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, formal_parameter_list p_formal_parameter_list, SyntaxTreeToken p_token_3)
		{
			indexer_declarator p_indexer_declarator_ref = new indexer_declarator(p_ref_readonly_optional, p_type, p_interface_type, p_token, p_token_1, p_token_2, p_formal_parameter_list, p_token_3);
			p_ref_readonly_optional.parent = p_indexer_declarator_ref;
			p_type.parent = p_indexer_declarator_ref;
			p_interface_type.parent = p_indexer_declarator_ref;
			p_token.parent = p_indexer_declarator_ref;
			p_token_1.parent = p_indexer_declarator_ref;
			p_token_2.parent = p_indexer_declarator_ref;
			p_formal_parameter_list.parent = p_indexer_declarator_ref;
			p_token_3.parent = p_indexer_declarator_ref;
			Raise_indexer_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_declarator.production_kind.g_indexer_declarator_2, p_indexer_declarator_ref);
			return p_indexer_declarator_ref;
		}
		#endregion
	};
}
