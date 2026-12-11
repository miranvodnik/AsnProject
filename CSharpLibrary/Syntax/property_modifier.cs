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
	// class associated with syntax rule property-modifier
	//

	[DataContract]
	public class	property_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule property-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule property-modifier
		{
			g_property_modifier_1 = 1,	// new

			g_property_modifier_2 = 2,	// public

			g_property_modifier_3 = 3,	// protected

			g_property_modifier_4 = 4,	// internal

			g_property_modifier_5 = 5,	// private

			g_property_modifier_6 = 6,	// static

			g_property_modifier_7 = 7,	// virtual

			g_property_modifier_8 = 8,	// sealed

			g_property_modifier_9 = 9,	// override

			g_property_modifier_10 = 10,	// abstract

			g_property_modifier_11 = 11,	// extern

			g_property_modifier_12 = 12,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule property-modifier

		// markers associated with production: property-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> static

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> virtual

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> sealed

		public enum production_marker_8 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> override

		public enum production_marker_9 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> abstract

		public enum production_marker_10 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> extern

		public enum production_marker_11 : ushort
		{
			final
		};

		// markers associated with production: property-modifier -> unsafe-modifier

		public enum production_marker_12 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule property-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule property-modifier

		//
		// Constructor associated with the following production(s)
		// property-modifier -> new

		// property-modifier -> public

		// property-modifier -> protected

		// property-modifier -> internal

		// property-modifier -> private

		// property-modifier -> static

		// property-modifier -> virtual

		// property-modifier -> sealed

		// property-modifier -> override

		// property-modifier -> abstract

		// property-modifier -> extern

		//

		public property_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._property_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_property_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_property_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_property_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_property_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_property_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			case production_kind.g_property_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_static = p_token;
				break;
			case production_kind.g_property_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_virtual = p_token;
				break;
			case production_kind.g_property_modifier_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sealed = p_token;
				break;
			case production_kind.g_property_modifier_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_override = p_token;
				break;
			case production_kind.g_property_modifier_10:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_abstract = p_token;
				break;
			case production_kind.g_property_modifier_11:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_extern = p_token;
				break;
			default:
				{
					string[] args = new string[] { "property_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// property-modifier -> unsafe-modifier

		//

		public property_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._property_modifier_ID, (uint) production_kind.g_property_modifier_12)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public property_modifier () { }

		// Copy constructor

		public property_modifier (property_modifier p_property_modifier) : base (p_property_modifier.id, p_property_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_property_modifier.appInfo;
			switch ((production_kind) p_property_modifier.kind)
			{
				case production_kind.g_property_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_property_modifier.m_new != null) ? new SyntaxTreeToken (p_property_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_property_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_property_modifier.m_public != null) ? new SyntaxTreeToken (p_property_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_property_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_property_modifier.m_protected != null) ? new SyntaxTreeToken (p_property_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_property_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_property_modifier.m_internal != null) ? new SyntaxTreeToken (p_property_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_property_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_property_modifier.m_private != null) ? new SyntaxTreeToken (p_property_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_property_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_static = (p_property_modifier.m_static != null) ? new SyntaxTreeToken (p_property_modifier.m_static) : null) != null) m_static.parent = this;
					break;
				case production_kind.g_property_modifier_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_virtual = (p_property_modifier.m_virtual != null) ? new SyntaxTreeToken (p_property_modifier.m_virtual) : null) != null) m_virtual.parent = this;
					break;
				case production_kind.g_property_modifier_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sealed = (p_property_modifier.m_sealed != null) ? new SyntaxTreeToken (p_property_modifier.m_sealed) : null) != null) m_sealed.parent = this;
					break;
				case production_kind.g_property_modifier_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_override = (p_property_modifier.m_override != null) ? new SyntaxTreeToken (p_property_modifier.m_override) : null) != null) m_override.parent = this;
					break;
				case production_kind.g_property_modifier_10:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_abstract = (p_property_modifier.m_abstract != null) ? new SyntaxTreeToken (p_property_modifier.m_abstract) : null) != null) m_abstract.parent = this;
					break;
				case production_kind.g_property_modifier_11:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_extern = (p_property_modifier.m_extern != null) ? new SyntaxTreeToken (p_property_modifier.m_extern) : null) != null) m_extern.parent = this;
					break;
				case production_kind.g_property_modifier_12:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_property_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_property_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "property_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new property_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();
			m_static?.Dispose ();
			m_virtual?.Dispose ();
			m_sealed?.Dispose ();
			m_override?.Dispose ();
			m_abstract?.Dispose ();
			m_extern?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule property-modifier

		// Content changing function(s) associated with production(s) of syntax rule property-modifier

		//
		// Content changing function associated with following production(s)
		// property-modifier -> new

		// property-modifier -> public

		// property-modifier -> protected

		// property-modifier -> internal

		// property-modifier -> private

		// property-modifier -> static

		// property-modifier -> virtual

		// property-modifier -> sealed

		// property-modifier -> override

		// property-modifier -> abstract

		// property-modifier -> extern

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_property_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_property_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_property_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_property_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_property_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			case production_kind.g_property_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_static = p_token;
				break;
			case production_kind.g_property_modifier_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_virtual = p_token;
				break;
			case production_kind.g_property_modifier_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sealed = p_token;
				break;
			case production_kind.g_property_modifier_9:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_override = p_token;
				break;
			case production_kind.g_property_modifier_10:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_abstract = p_token;
				break;
			case production_kind.g_property_modifier_11:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_extern = p_token;
				break;
			default:
				{
					string[] args = new string[] { "property_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// property-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_property_modifier_12;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule property-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				(m_static != null) && m_static.checkInclusion (element) ||
				(m_virtual != null) && m_virtual.checkInclusion (element) ||
				(m_sealed != null) && m_sealed.checkInclusion (element) ||
				(m_override != null) && m_override.checkInclusion (element) ||
				(m_abstract != null) && m_abstract.checkInclusion (element) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule property-modifier

		//
		// emit production tree node associated with any production of syntax rule property-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_property_modifier_1:
					// emit syntax tree node associated with production
					// property-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_2:
					// emit syntax tree node associated with production
					// property-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_3:
					// emit syntax tree node associated with production
					// property-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_4:
					// emit syntax tree node associated with production
					// property-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_5:
					// emit syntax tree node associated with production
					// property-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_6:
					// emit syntax tree node associated with production
					// property-modifier: static

					s += m_static.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_7:
					// emit syntax tree node associated with production
					// property-modifier: virtual

					s += m_virtual.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_8:
					// emit syntax tree node associated with production
					// property-modifier: sealed

					s += m_sealed.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_9:
					// emit syntax tree node associated with production
					// property-modifier: override

					s += m_override.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_10:
					// emit syntax tree node associated with production
					// property-modifier: abstract

					s += m_abstract.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_11:
					// emit syntax tree node associated with production
					// property-modifier: extern

					s += m_extern.Emit (depth - 1);
				break;
				case production_kind.g_property_modifier_12:
					// emit syntax tree node associated with production
					// property-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule property-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "property_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_property_modifier_1:
					// emit syntax tree node associated with production
					// property-modifier: new

					s += "new";
				break;
				case production_kind.g_property_modifier_2:
					// emit syntax tree node associated with production
					// property-modifier: public

					s += "public";
				break;
				case production_kind.g_property_modifier_3:
					// emit syntax tree node associated with production
					// property-modifier: protected

					s += "protected";
				break;
				case production_kind.g_property_modifier_4:
					// emit syntax tree node associated with production
					// property-modifier: internal

					s += "internal";
				break;
				case production_kind.g_property_modifier_5:
					// emit syntax tree node associated with production
					// property-modifier: private

					s += "private";
				break;
				case production_kind.g_property_modifier_6:
					// emit syntax tree node associated with production
					// property-modifier: static

					s += "static";
				break;
				case production_kind.g_property_modifier_7:
					// emit syntax tree node associated with production
					// property-modifier: virtual

					s += "virtual";
				break;
				case production_kind.g_property_modifier_8:
					// emit syntax tree node associated with production
					// property-modifier: sealed

					s += "sealed";
				break;
				case production_kind.g_property_modifier_9:
					// emit syntax tree node associated with production
					// property-modifier: override

					s += "override";
				break;
				case production_kind.g_property_modifier_10:
					// emit syntax tree node associated with production
					// property-modifier: abstract

					s += "abstract";
				break;
				case production_kind.g_property_modifier_11:
					// emit syntax tree node associated with production
					// property-modifier: extern

					s += "extern";
				break;
				case production_kind.g_property_modifier_12:
					// emit syntax tree node associated with production
					// property-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule property-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule property-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			property_modifier.production_kind kind = (property_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case property_modifier.production_kind.g_property_modifier_1:
					// traverse syntax tree node associated with production
					// property-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_2:
					// traverse syntax tree node associated with production
					// property-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_3:
					// traverse syntax tree node associated with production
					// property-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_4:
					// traverse syntax tree node associated with production
					// property-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_5:
					// traverse syntax tree node associated with production
					// property-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_6:
					// traverse syntax tree node associated with production
					// property-modifier: static

						m_static.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_7:
					// traverse syntax tree node associated with production
					// property-modifier: virtual

						m_virtual.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_8:
					// traverse syntax tree node associated with production
					// property-modifier: sealed

						m_sealed.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_9:
					// traverse syntax tree node associated with production
					// property-modifier: override

						m_override.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_10:
					// traverse syntax tree node associated with production
					// property-modifier: abstract

						m_abstract.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_11:
					// traverse syntax tree node associated with production
					// property-modifier: extern

						m_extern.Visit (visitor, appData);
				break;
				case property_modifier.production_kind.g_property_modifier_12:
					// traverse syntax tree node associated with production
					// property-modifier: unsafe-modifier

						m_unsafe_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
			m_static?.reparent (this);
			m_virtual?.reparent (this);
			m_sealed?.reparent (this);
			m_override?.reparent (this);
			m_abstract?.reparent (this);
			m_extern?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule property-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_static = null;
			m_virtual = null;
			m_sealed = null;
			m_override = null;
			m_abstract = null;
			m_extern = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule property-modifier

		// counter of all nodes associated with syntax rule property-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule property-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_static")] public SyntaxTreeToken m_static { get; private set; }
		[DataMember (Name = "m_virtual")] public SyntaxTreeToken m_virtual { get; private set; }
		[DataMember (Name = "m_sealed")] public SyntaxTreeToken m_sealed { get; private set; }
		[DataMember (Name = "m_override")] public SyntaxTreeToken m_override { get; private set; }
		[DataMember (Name = "m_abstract")] public SyntaxTreeToken m_abstract { get; private set; }
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule property-modifier

		// delegate function (callback) prototype associated with syntax rule property-modifier
		public delegate bool property_modifier_Callback (SyntaxTreeCallbackReason reason, property_modifier.production_kind kind, property_modifier p_property_modifier);

		// event associated with syntax rule property-modifier
		public event property_modifier_Callback property_modifier_Event;

		// event trigger associated with syntax rule property-modifier
		public bool Raise_property_modifier_Event (SyntaxTreeCallbackReason reason, property_modifier.production_kind kind, property_modifier p_property_modifier)
		{
			bool? status = property_modifier_Event?.Invoke (reason, kind, p_property_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule property-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule property-modifier
		//

		public void Traverse (property_modifier p_property_modifier)
		{
			if (p_property_modifier.isLocked())
				return;
			p_property_modifier.dolock();
			property_modifier.production_kind kind = (property_modifier.production_kind) p_property_modifier.kind;
			p_property_modifier.turn_reset ();
			if (Raise_property_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_property_modifier))
			switch (kind)
			{
				case property_modifier.production_kind.g_property_modifier_1:
					// traverse syntax tree node associated with production
					// property-modifier: new

				break;
				case property_modifier.production_kind.g_property_modifier_2:
					// traverse syntax tree node associated with production
					// property-modifier: public

				break;
				case property_modifier.production_kind.g_property_modifier_3:
					// traverse syntax tree node associated with production
					// property-modifier: protected

				break;
				case property_modifier.production_kind.g_property_modifier_4:
					// traverse syntax tree node associated with production
					// property-modifier: internal

				break;
				case property_modifier.production_kind.g_property_modifier_5:
					// traverse syntax tree node associated with production
					// property-modifier: private

				break;
				case property_modifier.production_kind.g_property_modifier_6:
					// traverse syntax tree node associated with production
					// property-modifier: static

				break;
				case property_modifier.production_kind.g_property_modifier_7:
					// traverse syntax tree node associated with production
					// property-modifier: virtual

				break;
				case property_modifier.production_kind.g_property_modifier_8:
					// traverse syntax tree node associated with production
					// property-modifier: sealed

				break;
				case property_modifier.production_kind.g_property_modifier_9:
					// traverse syntax tree node associated with production
					// property-modifier: override

				break;
				case property_modifier.production_kind.g_property_modifier_10:
					// traverse syntax tree node associated with production
					// property-modifier: abstract

				break;
				case property_modifier.production_kind.g_property_modifier_11:
					// traverse syntax tree node associated with production
					// property-modifier: extern

				break;
				case property_modifier.production_kind.g_property_modifier_12:
					// traverse syntax tree node associated with production
					// property-modifier: unsafe-modifier

					if (Raise_property_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_modifier))
						Traverse (p_property_modifier.m_unsafe_modifier);
					p_property_modifier.turn_inc ();
					Raise_property_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_property_modifier);
				break;
			}
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_property_modifier);
			p_property_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule property-modifier
		//

		public void TraverseCommon (property_modifier p_property_modifier)
		{
			property_modifier.production_kind kind = (property_modifier.production_kind) p_property_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_property_modifier))
			switch (kind)
			{
				case property_modifier.production_kind.g_property_modifier_1:
					// traverse syntax tree node associated with production
					// property-modifier: new

						TraverseCommon (p_property_modifier.m_new);
				break;
				case property_modifier.production_kind.g_property_modifier_2:
					// traverse syntax tree node associated with production
					// property-modifier: public

						TraverseCommon (p_property_modifier.m_public);
				break;
				case property_modifier.production_kind.g_property_modifier_3:
					// traverse syntax tree node associated with production
					// property-modifier: protected

						TraverseCommon (p_property_modifier.m_protected);
				break;
				case property_modifier.production_kind.g_property_modifier_4:
					// traverse syntax tree node associated with production
					// property-modifier: internal

						TraverseCommon (p_property_modifier.m_internal);
				break;
				case property_modifier.production_kind.g_property_modifier_5:
					// traverse syntax tree node associated with production
					// property-modifier: private

						TraverseCommon (p_property_modifier.m_private);
				break;
				case property_modifier.production_kind.g_property_modifier_6:
					// traverse syntax tree node associated with production
					// property-modifier: static

						TraverseCommon (p_property_modifier.m_static);
				break;
				case property_modifier.production_kind.g_property_modifier_7:
					// traverse syntax tree node associated with production
					// property-modifier: virtual

						TraverseCommon (p_property_modifier.m_virtual);
				break;
				case property_modifier.production_kind.g_property_modifier_8:
					// traverse syntax tree node associated with production
					// property-modifier: sealed

						TraverseCommon (p_property_modifier.m_sealed);
				break;
				case property_modifier.production_kind.g_property_modifier_9:
					// traverse syntax tree node associated with production
					// property-modifier: override

						TraverseCommon (p_property_modifier.m_override);
				break;
				case property_modifier.production_kind.g_property_modifier_10:
					// traverse syntax tree node associated with production
					// property-modifier: abstract

						TraverseCommon (p_property_modifier.m_abstract);
				break;
				case property_modifier.production_kind.g_property_modifier_11:
					// traverse syntax tree node associated with production
					// property-modifier: extern

						TraverseCommon (p_property_modifier.m_extern);
				break;
				case property_modifier.production_kind.g_property_modifier_12:
					// traverse syntax tree node associated with production
					// property-modifier: unsafe-modifier

						TraverseCommon (p_property_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_property_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule property-modifier

		//
		// create syntax tree node associated with production
		// property-modifier: new

		//

		public property_modifier property_modifier_1 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 1);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_1, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: public

		//

		public property_modifier property_modifier_2 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 2);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_2, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: protected

		//

		public property_modifier property_modifier_3 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 3);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_3, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: internal

		//

		public property_modifier property_modifier_4 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 4);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_4, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: private

		//

		public property_modifier property_modifier_5 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 5);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_5, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: static

		//

		public property_modifier property_modifier_6 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 6);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_6, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: virtual

		//

		public property_modifier property_modifier_7 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 7);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_7, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: sealed

		//

		public property_modifier property_modifier_8 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 8);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_8, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: override

		//

		public property_modifier property_modifier_9 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 9);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_9, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: abstract

		//

		public property_modifier property_modifier_10 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 10);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_10, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: extern

		//

		public property_modifier property_modifier_11 (SyntaxTreeToken p_token)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_token, 11);
			p_token.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_11, p_property_modifier_ref);
			return p_property_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// property-modifier: unsafe-modifier

		//

		public property_modifier property_modifier_12 (unsafe_modifier p_unsafe_modifier)
		{
			property_modifier p_property_modifier_ref = new property_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_property_modifier_ref;
			Raise_property_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, property_modifier.production_kind.g_property_modifier_12, p_property_modifier_ref);
			return p_property_modifier_ref;
		}
		#endregion
	};
}
