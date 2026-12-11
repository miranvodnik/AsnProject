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
	// class associated with syntax rule unbound-type-name
	//

	[DataContract]
	public class	unbound_type_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unbound-type-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unbound-type-name
		{
			g_unbound_type_name_1 = 1,	// unbound-type-name-head generic-dimension-specifier-optional

		};
		#endregion
		#region production markers associated with the syntax rule unbound-type-name

		// markers associated with production: unbound-type-name -> unbound-type-name-head generic-dimension-specifier-optional

		public enum production_marker_1 : ushort
		{
			m_unbound_type_name_head,
			m_generic_dimension_specifier_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unbound-type-name

		// Constructor declaration(s) associated with production(s) of syntax rule unbound-type-name

		//
		// Constructor associated with the following production(s)
		// unbound-type-name -> unbound-type-name-head generic-dimension-specifier-optional

		//

		public unbound_type_name (unbound_type_name_head p_unbound_type_name_head, generic_dimension_specifier_optional p_generic_dimension_specifier_optional) : base ((uint) ProductionID._unbound_type_name_ID, (uint) production_kind.g_unbound_type_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_unbound_type_name_head = p_unbound_type_name_head;
			children[1] = m_generic_dimension_specifier_optional = p_generic_dimension_specifier_optional;
		}

		public unbound_type_name () { }

		// Copy constructor

		public unbound_type_name (unbound_type_name p_unbound_type_name) : base (p_unbound_type_name.id, p_unbound_type_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unbound_type_name.appInfo;
			switch ((production_kind) p_unbound_type_name.kind)
			{
				case production_kind.g_unbound_type_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_unbound_type_name_head = (p_unbound_type_name.m_unbound_type_name_head != null) ? new unbound_type_name_head (p_unbound_type_name.m_unbound_type_name_head) : null) != null) m_unbound_type_name_head.parent = this;
					if ((children [1] = m_generic_dimension_specifier_optional = (p_unbound_type_name.m_generic_dimension_specifier_optional != null) ? new generic_dimension_specifier_optional (p_unbound_type_name.m_generic_dimension_specifier_optional) : null) != null) m_generic_dimension_specifier_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unbound_type_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unbound_type_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unbound_type_name_head?.Dispose ();
			m_generic_dimension_specifier_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unbound-type-name

		// Content changing function(s) associated with production(s) of syntax rule unbound-type-name

		//
		// Content changing function associated with following production(s)
		// unbound-type-name -> unbound-type-name-head generic-dimension-specifier-optional

		//

		public void change(unbound_type_name_head p_unbound_type_name_head, generic_dimension_specifier_optional p_generic_dimension_specifier_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_unbound_type_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_unbound_type_name_head = p_unbound_type_name_head;
			children [1] = m_generic_dimension_specifier_optional = p_generic_dimension_specifier_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unbound-type-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unbound_type_name_head != null) && m_unbound_type_name_head.checkInclusion (element) ||
				(m_generic_dimension_specifier_optional != null) && m_generic_dimension_specifier_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unbound-type-name

		//
		// emit production tree node associated with any production of syntax rule unbound-type-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unbound_type_name_1:
					// emit syntax tree node associated with production
					// unbound-type-name: unbound-type-name-head generic-dimension-specifier-optional

					s += m_unbound_type_name_head.Emit (depth - 1);
					s += " ";
					s += m_generic_dimension_specifier_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule unbound-type-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unbound_type_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unbound_type_name_1:
					// emit syntax tree node associated with production
					// unbound-type-name: unbound-type-name-head generic-dimension-specifier-optional

					s += m_unbound_type_name_head.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_generic_dimension_specifier_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unbound-type-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unbound-type-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unbound_type_name.production_kind kind = (unbound_type_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unbound_type_name.production_kind.g_unbound_type_name_1:
					// traverse syntax tree node associated with production
					// unbound-type-name: unbound-type-name-head generic-dimension-specifier-optional

						m_unbound_type_name_head.Visit (visitor, appData);
						m_generic_dimension_specifier_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_unbound_type_name_head?.reparent (this);
			m_generic_dimension_specifier_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unbound-type-name
		//

		public void _init ()
		{
			m_unbound_type_name_head = null;
			m_generic_dimension_specifier_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unbound-type-name

		// counter of all nodes associated with syntax rule unbound-type-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unbound-type-name
		[DataMember (Name = "m_unbound_type_name_head")] public unbound_type_name_head m_unbound_type_name_head { get; private set; }
		[DataMember (Name = "m_generic_dimension_specifier_optional")] public generic_dimension_specifier_optional m_generic_dimension_specifier_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unbound-type-name

		// delegate function (callback) prototype associated with syntax rule unbound-type-name
		public delegate bool unbound_type_name_Callback (SyntaxTreeCallbackReason reason, unbound_type_name.production_kind kind, unbound_type_name p_unbound_type_name);

		// event associated with syntax rule unbound-type-name
		public event unbound_type_name_Callback unbound_type_name_Event;

		// event trigger associated with syntax rule unbound-type-name
		public bool Raise_unbound_type_name_Event (SyntaxTreeCallbackReason reason, unbound_type_name.production_kind kind, unbound_type_name p_unbound_type_name)
		{
			bool? status = unbound_type_name_Event?.Invoke (reason, kind, p_unbound_type_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unbound-type-name
		//
		// traverse syntax tree node associated with any production of syntax rule unbound-type-name
		//

		public void Traverse (unbound_type_name p_unbound_type_name)
		{
			if (p_unbound_type_name.isLocked())
				return;
			p_unbound_type_name.dolock();
			unbound_type_name.production_kind kind = (unbound_type_name.production_kind) p_unbound_type_name.kind;
			p_unbound_type_name.turn_reset ();
			if (Raise_unbound_type_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unbound_type_name))
			switch (kind)
			{
				case unbound_type_name.production_kind.g_unbound_type_name_1:
					// traverse syntax tree node associated with production
					// unbound-type-name: unbound-type-name-head generic-dimension-specifier-optional

					if (Raise_unbound_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name))
						Traverse (p_unbound_type_name.m_unbound_type_name_head);
					p_unbound_type_name.turn_inc ();
					if (Raise_unbound_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name))
						Traverse (p_unbound_type_name.m_generic_dimension_specifier_optional);
					p_unbound_type_name.turn_inc ();
					Raise_unbound_type_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unbound_type_name);
				break;
			}
			Raise_unbound_type_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unbound_type_name);
			p_unbound_type_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unbound-type-name
		//

		public void TraverseCommon (unbound_type_name p_unbound_type_name)
		{
			unbound_type_name.production_kind kind = (unbound_type_name.production_kind) p_unbound_type_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unbound_type_name))
			switch (kind)
			{
				case unbound_type_name.production_kind.g_unbound_type_name_1:
					// traverse syntax tree node associated with production
					// unbound-type-name: unbound-type-name-head generic-dimension-specifier-optional

						TraverseCommon (p_unbound_type_name.m_unbound_type_name_head);
						TraverseCommon (p_unbound_type_name.m_generic_dimension_specifier_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unbound_type_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unbound-type-name

		//
		// create syntax tree node associated with production
		// unbound-type-name: unbound-type-name-head generic-dimension-specifier-optional

		//

		public unbound_type_name unbound_type_name_1 (unbound_type_name_head p_unbound_type_name_head, generic_dimension_specifier_optional p_generic_dimension_specifier_optional)
		{
			unbound_type_name p_unbound_type_name_ref = new unbound_type_name(p_unbound_type_name_head, p_generic_dimension_specifier_optional);
			p_unbound_type_name_head.parent = p_unbound_type_name_ref;
			p_generic_dimension_specifier_optional.parent = p_unbound_type_name_ref;
			Raise_unbound_type_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unbound_type_name.production_kind.g_unbound_type_name_1, p_unbound_type_name_ref);
			return p_unbound_type_name_ref;
		}
		#endregion
	};
}
