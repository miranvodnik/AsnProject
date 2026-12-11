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
	// class associated with syntax rule tuple-type-element
	//

	[DataContract]
	public class	tuple_type_element : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule tuple-type-element
		public enum production_kind : ushort	// enumerated production(s) of syntax rule tuple-type-element
		{
			g_tuple_type_element_1 = 1,	// type identifier-optional

		};
		#endregion
		#region production markers associated with the syntax rule tuple-type-element

		// markers associated with production: tuple-type-element -> type identifier-optional

		public enum production_marker_1 : ushort
		{
			m_type,
			m_identifier_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule tuple-type-element

		// Constructor declaration(s) associated with production(s) of syntax rule tuple-type-element

		//
		// Constructor associated with the following production(s)
		// tuple-type-element -> type identifier-optional

		//

		public tuple_type_element (type p_type, identifier_optional p_identifier_optional) : base ((uint) ProductionID._tuple_type_element_ID, (uint) production_kind.g_tuple_type_element_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_type = p_type;
			children[1] = m_identifier_optional = p_identifier_optional;
		}

		public tuple_type_element () { }

		// Copy constructor

		public tuple_type_element (tuple_type_element p_tuple_type_element) : base (p_tuple_type_element.id, p_tuple_type_element.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_tuple_type_element.appInfo;
			switch ((production_kind) p_tuple_type_element.kind)
			{
				case production_kind.g_tuple_type_element_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_type = (p_tuple_type_element.m_type != null) ? new type (p_tuple_type_element.m_type) : null) != null) m_type.parent = this;
					if ((children [1] = m_identifier_optional = (p_tuple_type_element.m_identifier_optional != null) ? new identifier_optional (p_tuple_type_element.m_identifier_optional) : null) != null) m_identifier_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "tuple_type_element" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new tuple_type_element (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();
			m_identifier_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule tuple-type-element

		// Content changing function(s) associated with production(s) of syntax rule tuple-type-element

		//
		// Content changing function associated with following production(s)
		// tuple-type-element -> type identifier-optional

		//

		public void change(type p_type, identifier_optional p_identifier_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_tuple_type_element_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_type = p_type;
			children [1] = m_identifier_optional = p_identifier_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule tuple-type-element
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_identifier_optional != null) && m_identifier_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule tuple-type-element

		//
		// emit production tree node associated with any production of syntax rule tuple-type-element
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_tuple_type_element_1:
					// emit syntax tree node associated with production
					// tuple-type-element: type identifier-optional

					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_identifier_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule tuple-type-element
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "tuple_type_element (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_tuple_type_element_1:
					// emit syntax tree node associated with production
					// tuple-type-element: type identifier-optional

					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_identifier_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule tuple-type-element

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type-element with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			tuple_type_element.production_kind kind = (tuple_type_element.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case tuple_type_element.production_kind.g_tuple_type_element_1:
					// traverse syntax tree node associated with production
					// tuple-type-element: type identifier-optional

						m_type.Visit (visitor, appData);
						m_identifier_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
			m_identifier_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule tuple-type-element
		//

		public void _init ()
		{
			m_type = null;
			m_identifier_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule tuple-type-element

		// counter of all nodes associated with syntax rule tuple-type-element
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule tuple-type-element
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_identifier_optional")] public identifier_optional m_identifier_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule tuple-type-element

		// delegate function (callback) prototype associated with syntax rule tuple-type-element
		public delegate bool tuple_type_element_Callback (SyntaxTreeCallbackReason reason, tuple_type_element.production_kind kind, tuple_type_element p_tuple_type_element);

		// event associated with syntax rule tuple-type-element
		public event tuple_type_element_Callback tuple_type_element_Event;

		// event trigger associated with syntax rule tuple-type-element
		public bool Raise_tuple_type_element_Event (SyntaxTreeCallbackReason reason, tuple_type_element.production_kind kind, tuple_type_element p_tuple_type_element)
		{
			bool? status = tuple_type_element_Event?.Invoke (reason, kind, p_tuple_type_element);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule tuple-type-element
		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type-element
		//

		public void Traverse (tuple_type_element p_tuple_type_element)
		{
			if (p_tuple_type_element.isLocked())
				return;
			p_tuple_type_element.dolock();
			tuple_type_element.production_kind kind = (tuple_type_element.production_kind) p_tuple_type_element.kind;
			p_tuple_type_element.turn_reset ();
			if (Raise_tuple_type_element_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_tuple_type_element))
			switch (kind)
			{
				case tuple_type_element.production_kind.g_tuple_type_element_1:
					// traverse syntax tree node associated with production
					// tuple-type-element: type identifier-optional

					if (Raise_tuple_type_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_type_element))
						Traverse (p_tuple_type_element.m_type);
					p_tuple_type_element.turn_inc ();
					if (Raise_tuple_type_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_type_element))
						Traverse (p_tuple_type_element.m_identifier_optional);
					p_tuple_type_element.turn_inc ();
					Raise_tuple_type_element_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_tuple_type_element);
				break;
			}
			Raise_tuple_type_element_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_tuple_type_element);
			p_tuple_type_element.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule tuple-type-element
		//

		public void TraverseCommon (tuple_type_element p_tuple_type_element)
		{
			tuple_type_element.production_kind kind = (tuple_type_element.production_kind) p_tuple_type_element.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_tuple_type_element))
			switch (kind)
			{
				case tuple_type_element.production_kind.g_tuple_type_element_1:
					// traverse syntax tree node associated with production
					// tuple-type-element: type identifier-optional

						TraverseCommon (p_tuple_type_element.m_type);
						TraverseCommon (p_tuple_type_element.m_identifier_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_tuple_type_element);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule tuple-type-element

		//
		// create syntax tree node associated with production
		// tuple-type-element: type identifier-optional

		//

		public tuple_type_element tuple_type_element_1 (type p_type, identifier_optional p_identifier_optional)
		{
			tuple_type_element p_tuple_type_element_ref = new tuple_type_element(p_type, p_identifier_optional);
			p_type.parent = p_tuple_type_element_ref;
			p_identifier_optional.parent = p_tuple_type_element_ref;
			Raise_tuple_type_element_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, tuple_type_element.production_kind.g_tuple_type_element_1, p_tuple_type_element_ref);
			return p_tuple_type_element_ref;
		}
		#endregion
	};
}
